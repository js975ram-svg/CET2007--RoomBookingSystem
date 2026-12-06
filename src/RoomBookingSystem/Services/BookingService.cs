using System.Globalization;
using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Interfaces;
using RoomBookingSystem.Models;
using RoomBookingSystem.Patterns;

namespace RoomBookingSystem.Services;

/// <summary>
/// The booking rules of the system. This class decides whether a booking may be
/// created and keeps the booking list; it holds no console code and no file
/// paths of its own, which is what makes it straightforward to unit test.
/// </summary>
public sealed class BookingService
{
    private readonly List<Booking> _bookings = new();
    private readonly JsonDataStore _dataStore;
    private readonly ILoggerService _logger;
    private readonly string _path;

    public BookingService(JsonDataStore dataStore, ILoggerService logger, string path)
    {
        ArgumentNullException.ThrowIfNull(dataStore);
        ArgumentNullException.ThrowIfNull(logger);

        _dataStore = dataStore;
        _logger = logger;
        _path = path;
    }

    public IReadOnlyList<Booking> Bookings => _bookings;

    public int Count => _bookings.Count;

    /// <summary>
    /// Creates a booking once the room passes its own suitability rules and no
    /// existing booking for that room overlaps the requested time.
    /// </summary>
    /// <exception cref="RoomUnsuitableException">The room fails a suitability rule.</exception>
    /// <exception cref="BookingConflictException">The room is already booked at that time.</exception>
    public Booking CreateBooking(Room room, TeachingSession session)
    {
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(session);

        // Rule 1: capacity, equipment, and whatever else this room type requires.
        // The call is polymorphic: which rules run depends on the room's type.
        var suitability = room.CheckSuitability(session);

        if (!suitability.IsSuitable)
        {
            _logger.Log($"REJECTED booking for room {room.Id} ({session}): {suitability.Describe()}");

            throw new RoomUnsuitableException(
                $"Room {room.Id} is not suitable for this session. {suitability.Describe()}");
        }

        // Rule 2: no clash with an existing booking for the same room.
        var clash = FindConflict(room.Id, session);

        if (clash is not null)
        {
            _logger.Log(
                $"REJECTED booking for room {room.Id} ({session}): " +
                $"clashes with {clash.BookingId} at {clash.Session.TimeRange()}");

            throw new BookingConflictException(
                $"Room {room.Id} is already booked on {session.Date:yyyy-MM-dd} " +
                $"from {clash.Session.TimeRange()} for {clash.Session.ModuleName} " +
                $"(booking {clash.BookingId}).");
        }

        var booking = new Booking(NextBookingId(), room.Id, session, DateTime.Now);
        _bookings.Add(booking);

        _logger.Log($"CREATED booking {booking.BookingId} for room {room.Id}: {session}");

        return booking;
    }

    /// <summary>
    /// Returns the first existing booking for the room that overlaps the session,
    /// or null when the slot is free.
    /// </summary>
    public Booking? FindConflict(string roomId, TeachingSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (string.IsNullOrWhiteSpace(roomId))
        {
            return null;
        }

        foreach (var booking in _bookings)
        {
            if (string.Equals(booking.RoomId, roomId.Trim(), StringComparison.OrdinalIgnoreCase)
                && booking.Session.OverlapsWith(session))
            {
                return booking;
            }
        }

        return null;
    }

    /// <summary>All bookings for one room, in the order they were created.</summary>
    public List<Booking> BookingsForRoom(string roomId)
    {
        var matches = new List<Booking>();

        if (string.IsNullOrWhiteSpace(roomId))
        {
            return matches;
        }

        foreach (var booking in _bookings)
        {
            if (string.Equals(booking.RoomId, roomId.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(booking);
            }
        }

        return matches;
    }

    /// <summary>
    /// Loads bookings from JSON. A record with a malformed date, time or cohort
    /// size is reported and skipped: one bad row in a booking history should not
    /// stop the application from starting.
    /// </summary>
    /// <returns>Warnings describing any records that were skipped.</returns>
    public List<string> Load()
    {
        var records = _dataStore.Load<BookingRecord>(_path);
        var warnings = new List<string>();

        _bookings.Clear();

        foreach (var record in records)
        {
            try
            {
                _bookings.Add(ToBooking(record));
            }
            catch (Exception ex) when (ex is InvalidSessionException or DataFileException or ArgumentException)
            {
                var warning = $"Skipped booking '{record.BookingId}': {ex.Message}";
                warnings.Add(warning);
                _logger.Log($"WARNING {warning}");
            }
        }

        _logger.Log($"Loaded {_bookings.Count} bookings from {_path} ({warnings.Count} skipped).");

        return warnings;
    }

    /// <summary>Writes the current bookings back to JSON.</summary>
    public void Save()
    {
        var records = new List<BookingRecord>();

        foreach (var booking in _bookings)
        {
            records.Add(new BookingRecord
            {
                BookingId = booking.BookingId,
                RoomId = booking.RoomId,
                ModuleName = booking.Session.ModuleName,
                NumberOfStudents = booking.Session.NumberOfStudents,
                RequiredEquipment = new List<string>(booking.Session.RequiredEquipment),
                Date = booking.Session.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                StartTime = booking.Session.StartTime.ToString("HH\\:mm", CultureInfo.InvariantCulture),
                EndTime = booking.Session.EndTime.ToString("HH\\:mm", CultureInfo.InvariantCulture),
                CreatedAt = booking.CreatedAt
            });
        }

        _dataStore.Save(_path, records);
        _logger.Log($"Saved {records.Count} bookings to {_path}.");
    }

    /// <summary>
    /// Converts a file record into a domain object, parsing the date and times
    /// explicitly so a malformed value produces a message naming the field.
    /// </summary>
    private static Booking ToBooking(BookingRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        if (!DateOnly.TryParseExact(
                record.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            throw new DataFileException(
                $"the date '{record.Date}' is not in the expected yyyy-MM-dd format");
        }

        if (!TimeOnly.TryParseExact(
                record.StartTime, "HH\\:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
        {
            throw new DataFileException(
                $"the start time '{record.StartTime}' is not in the expected HH:mm format");
        }

        if (!TimeOnly.TryParseExact(
                record.EndTime, "HH\\:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
        {
            throw new DataFileException(
                $"the end time '{record.EndTime}' is not in the expected HH:mm format");
        }

        // The TeachingSession constructor applies the remaining validation.
        var session = new TeachingSession(
            record.ModuleName, record.NumberOfStudents, record.RequiredEquipment, date, start, end);

        var bookingId = string.IsNullOrWhiteSpace(record.BookingId)
            ? $"BK{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}"
            : record.BookingId;

        var createdAt = record.CreatedAt == default ? DateTime.Now : record.CreatedAt;

        return new Booking(bookingId, record.RoomId, session, createdAt);
    }

    /// <summary>
    /// Generates the next identifier in the BK0001 series, continuing from the
    /// highest number already in use so reloaded data does not collide.
    /// </summary>
    private string NextBookingId()
    {
        var highest = 0;

        foreach (var booking in _bookings)
        {
            if (booking.BookingId.Length > 2
                && booking.BookingId.StartsWith("BK", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(booking.BookingId[2..], out var number)
                && number > highest)
            {
                highest = number;
            }
        }

        return $"BK{highest + 1:D4}";
    }
}

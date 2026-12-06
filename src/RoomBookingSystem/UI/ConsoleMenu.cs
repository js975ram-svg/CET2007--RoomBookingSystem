using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Interfaces;
using RoomBookingSystem.Models;
using RoomBookingSystem.Patterns;
using RoomBookingSystem.Services;

namespace RoomBookingSystem.UI;

/// <summary>
/// The console presentation layer: it draws menus, collects input and displays
/// results. All booking rules live in <see cref="BookingService"/> and all data
/// access in the repository, so this class only decides what the user sees.
/// </summary>
public sealed class ConsoleMenu
{
    private readonly RoomRepository _rooms;
    private readonly BookingService _bookings;
    private readonly ILoggerService _logger;

    /// <summary>
    /// The sort orders offered to the user. Adding another order here is the only
    /// change needed to expose it: this is the benefit of the Strategy pattern.
    /// </summary>
    private readonly List<ISortStrategy<Room>> _sortStrategies = new()
    {
        new SortByCapacityAscending(),
        new SortByCapacityDescending(),
        new SortByName(),
        new SortById(),
        new SortByRoomType()
    };

    public ConsoleMenu(RoomRepository rooms, BookingService bookings, ILoggerService logger)
    {
        ArgumentNullException.ThrowIfNull(rooms);
        ArgumentNullException.ThrowIfNull(bookings);
        ArgumentNullException.ThrowIfNull(logger);

        _rooms = rooms;
        _bookings = bookings;
        _logger = logger;
    }

    /// <summary>Loads the data files, then runs the menu until the user exits.</summary>
    public void Run()
    {
        Console.WriteLine("====================================================");
        Console.WriteLine("   University Room Booking System");
        Console.WriteLine("====================================================");
        Console.WriteLine();

        if (!LoadData())
        {
            // Without room data there is nothing the system can usefully do.
            Console.WriteLine();
            Console.WriteLine("The system cannot start without valid room data. Press Enter to close.");
            Console.ReadLine();
            return;
        }

        var running = true;

        while (running)
        {
            ShowMenu();

            var choice = ConsoleInput.ReadInt("Select an option (1-7): ", 1, 7);
            Console.WriteLine();

            try
            {
                running = HandleChoice(choice);
            }
            catch (BookingSystemException ex)
            {
                // Every error the application raises on purpose lands here, so a
                // bad choice or a data problem never ends the program.
                Console.WriteLine($"  {ex.Message}");
            }

            if (running)
            {
                ConsoleInput.Pause();
                Console.WriteLine();
            }
        }
    }

    /// <summary>Returns false when the user has chosen to exit.</summary>
    private bool HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1:
                ViewRooms();
                return true;

            case 2:
                CheckSuitability();
                return true;

            case 3:
                CreateBooking();
                return true;

            case 4:
                SearchRooms();
                return true;

            case 5:
                SortRooms();
                return true;

            case 6:
                ViewBookings();
                return true;

            case 7:
                Exit();
                return false;

            default:
                // Unreachable: ConsoleInput.ReadInt already constrained the range.
                Console.WriteLine("  That option is not recognised.");
                return true;
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("  1. View all rooms");
        Console.WriteLine("  2. Check room suitability for a session");
        Console.WriteLine("  3. Create a booking");
        Console.WriteLine("  4. Search rooms");
        Console.WriteLine("  5. Sort rooms");
        Console.WriteLine("  6. View bookings");
        Console.WriteLine("  7. Save and exit");
        Console.WriteLine("----------------------------------------------------");
    }

    /// <summary>
    /// Loads rooms and bookings. Room data is essential, so a failure there stops
    /// the application; booking data is not, so a missing or damaged booking file
    /// is reported and the system starts with an empty booking list.
    /// </summary>
    private bool LoadData()
    {
        try
        {
            _rooms.Load();
            Console.WriteLine($"Loaded {_rooms.Count} rooms.");
        }
        catch (DataFileException ex)
        {
            Console.WriteLine($"Could not load the room data: {ex.Message}");
            return false;
        }

        try
        {
            var warnings = _bookings.Load();
            Console.WriteLine($"Loaded {_bookings.Count} existing bookings.");

            foreach (var warning in warnings)
            {
                Console.WriteLine($"  Warning: {warning}");
            }
        }
        catch (DataFileException ex)
        {
            Console.WriteLine($"Could not load the booking data: {ex.Message}");
            Console.WriteLine("Starting with no existing bookings.");
            _logger.Log($"WARNING booking data could not be loaded: {ex.Message}");
        }

        return true;
    }

    private void ViewRooms()
    {
        Console.WriteLine($"All rooms ({_rooms.Count}):");
        Console.WriteLine();
        PrintRooms(_rooms.GetAll());
    }

    /// <summary>
    /// Reports every room against one session, showing why each unsuitable room
    /// was rejected. The explanation comes from the room itself, so each room
    /// type contributes its own reasons.
    /// </summary>
    private void CheckSuitability()
    {
        Console.WriteLine("Describe the teaching session:");
        var session = ReadSession();

        Console.WriteLine();
        Console.WriteLine($"Checking {_rooms.Count} rooms against: {session}");
        Console.WriteLine();

        var suitableCount = 0;

        foreach (var room in _rooms.GetAll())
        {
            var result = room.CheckSuitability(session);

            if (result.IsSuitable)
            {
                suitableCount++;
                Console.WriteLine($"  SUITABLE      {room.Id,-6} {room.Name}");
            }
            else
            {
                Console.WriteLine($"  not suitable  {room.Id,-6} {room.Name}");
                Console.WriteLine($"                {result.Describe()}");
            }
        }

        Console.WriteLine();
        Console.WriteLine($"{suitableCount} of {_rooms.Count} rooms are suitable " +
                          "(before checking for booking clashes).");

        _logger.Log($"Checked suitability for {session}: {suitableCount} suitable rooms.");
    }

    private void CreateBooking()
    {
        Console.WriteLine("Describe the teaching session:");
        var session = ReadSession();

        Console.WriteLine();
        var roomId = ConsoleInput.ReadRequiredText("Room ID to book: ");

        var room = _rooms.GetById(roomId);

        if (room is null)
        {
            throw new RoomNotFoundException(roomId);
        }

        // Any rule failure is raised as an exception by the service and reported
        // by the handler in Run, so the happy path below stays readable.
        var booking = _bookings.CreateBooking(room, session);

        Console.WriteLine();
        Console.WriteLine($"  Booking confirmed: {booking.BookingId}");
        Console.WriteLine($"  Room    : {room.Id} - {room.Name} ({room.RoomType})");
        Console.WriteLine($"  Session : {booking.Session}");

        try
        {
            _bookings.Save();
            Console.WriteLine("  Saved to the booking file.");
        }
        catch (DataFileException ex)
        {
            // The booking is valid and held in memory; only the write failed.
            Console.WriteLine($"  Warning: the booking could not be written to disk - {ex.Message}");
        }
    }

    private void SearchRooms()
    {
        Console.WriteLine("Search rooms by:");
        Console.WriteLine("  1. Room ID (binary search)");
        Console.WriteLine("  2. Room name (linear search)");
        Console.WriteLine();

        var choice = ConsoleInput.ReadInt("Select an option (1-2): ", 1, 2);
        Console.WriteLine();

        if (choice == 1)
        {
            var id = ConsoleInput.ReadRequiredText("Room ID: ");
            var room = _rooms.GetById(id);

            Console.WriteLine();

            if (room is null)
            {
                Console.WriteLine($"  No room has the identifier '{id}'.");
            }
            else
            {
                PrintRooms(new List<Room> { room });
            }

            _logger.Log($"Searched for room ID '{id}': {(room is null ? "no match" : "found")}.");
        }
        else
        {
            var fragment = ConsoleInput.ReadRequiredText("Room name contains: ");
            var matches = _rooms.FindByName(fragment);

            Console.WriteLine();

            if (matches.Count == 0)
            {
                Console.WriteLine($"  No room name contains '{fragment}'.");
            }
            else
            {
                Console.WriteLine($"  {matches.Count} match(es):");
                Console.WriteLine();
                PrintRooms(matches);
            }

            _logger.Log($"Searched room names for '{fragment}': {matches.Count} match(es).");
        }
    }

    private void SortRooms()
    {
        Console.WriteLine("Sort rooms by:");

        for (var i = 0; i < _sortStrategies.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_sortStrategies[i].Description}");
        }

        Console.WriteLine();
        var choice = ConsoleInput.ReadInt($"Select an option (1-{_sortStrategies.Count}): ", 1, _sortStrategies.Count);

        // The chosen strategy is used through the interface: this method does not
        // know or care which comparison rule it is about to run.
        var strategy = _sortStrategies[choice - 1];
        var sorted = strategy.Sort(_rooms.GetAll());

        Console.WriteLine();
        Console.WriteLine($"Rooms sorted by {strategy.Description}, using insertion sort:");
        Console.WriteLine();
        PrintRooms(sorted);

        _logger.Log($"Sorted {sorted.Count} rooms by {strategy.Description}.");
    }

    private void ViewBookings()
    {
        if (_bookings.Count == 0)
        {
            Console.WriteLine("There are no bookings yet.");
            return;
        }

        Console.WriteLine($"All bookings ({_bookings.Count}):");
        Console.WriteLine();

        foreach (var booking in _bookings.Bookings)
        {
            var room = _rooms.GetById(booking.RoomId);
            var roomName = room is null ? "(unknown room)" : room.Name;

            Console.WriteLine($"  {booking.BookingId,-8} {booking.RoomId,-6} {roomName,-26} {booking.Session}");
        }
    }

    private void Exit()
    {
        Console.WriteLine("Saving data...");

        try
        {
            _rooms.Save();
            _bookings.Save();
            Console.WriteLine("Data saved.");
        }
        catch (DataFileException ex)
        {
            Console.WriteLine($"Warning: the data could not be saved - {ex.Message}");
        }

        _logger.Log("Application closed by the user.");

        Console.WriteLine();
        Console.WriteLine("Goodbye.");
    }

    /// <summary>
    /// Collects the details of a teaching session. The constructor of
    /// <see cref="TeachingSession"/> validates the combination of values, and an
    /// invalid one is reported here so the user can correct it immediately.
    /// </summary>
    private static TeachingSession ReadSession()
    {
        while (true)
        {
            var moduleName = ConsoleInput.ReadRequiredText("  Module name          : ");
            var students = ConsoleInput.ReadInt("  Number of students   : ", 1, 1000);
            var equipment = ConsoleInput.ReadOptionalList("  Required equipment   (comma separated, or blank): ");
            var date = ConsoleInput.ReadDate("  Date (yyyy-MM-dd)    : ");
            var start = ConsoleInput.ReadTime("  Start time (HH:mm)   : ");
            var end = ConsoleInput.ReadTime("  End time (HH:mm)     : ");

            try
            {
                return new TeachingSession(moduleName, students, equipment, date, start, end);
            }
            catch (InvalidSessionException ex)
            {
                Console.WriteLine();
                Console.WriteLine($"  {ex.Message}");
                Console.WriteLine("  Please enter the session details again.");
                Console.WriteLine();
            }
        }
    }

    private static void PrintRooms(IReadOnlyList<Room> rooms)
    {
        if (rooms.Count == 0)
        {
            Console.WriteLine("  (no rooms to show)");
            return;
        }

        Console.WriteLine($"  {"ID",-6} {"Name",-26} {"Type",-16} {"Cap",4} Equipment");
        Console.WriteLine("  " + new string('-', 86));

        foreach (var room in rooms)
        {
            Console.WriteLine($"  {room}");
        }
    }
}

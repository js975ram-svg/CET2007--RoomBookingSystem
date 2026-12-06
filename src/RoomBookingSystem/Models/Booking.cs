namespace RoomBookingSystem.Models;

/// <summary>
/// A confirmed booking: one teaching session placed in one room.
/// </summary>
public sealed class Booking
{
    public string BookingId { get; }
    public string RoomId { get; }
    public TeachingSession Session { get; }
    public DateTime CreatedAt { get; }

    public Booking(string bookingId, string roomId, TeachingSession session, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(bookingId))
        {
            throw new ArgumentException("A booking identifier is required.", nameof(bookingId));
        }

        if (string.IsNullOrWhiteSpace(roomId))
        {
            throw new ArgumentException("A room identifier is required.", nameof(roomId));
        }

        ArgumentNullException.ThrowIfNull(session);

        BookingId = bookingId.Trim();
        RoomId = roomId.Trim();
        Session = session;
        CreatedAt = createdAt;
    }

    public override string ToString() =>
        $"{BookingId,-10} room {RoomId,-6} {Session}";
}

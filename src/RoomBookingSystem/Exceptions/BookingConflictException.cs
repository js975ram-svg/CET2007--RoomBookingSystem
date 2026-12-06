namespace RoomBookingSystem.Exceptions;

/// <summary>
/// Raised when a requested booking overlaps a booking that already exists
/// for the same room on the same date.
/// </summary>
public sealed class BookingConflictException : BookingSystemException
{
    public BookingConflictException(string message) : base(message) { }
}

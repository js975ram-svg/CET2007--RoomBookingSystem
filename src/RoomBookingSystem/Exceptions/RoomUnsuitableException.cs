namespace RoomBookingSystem.Exceptions;

/// <summary>
/// Raised when a room fails one or more suitability checks for a teaching session.
/// </summary>
public sealed class RoomUnsuitableException : BookingSystemException
{
    public RoomUnsuitableException(string message) : base(message) { }
}

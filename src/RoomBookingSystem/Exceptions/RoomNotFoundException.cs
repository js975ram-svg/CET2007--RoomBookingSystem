namespace RoomBookingSystem.Exceptions;

/// <summary>
/// Raised when no room exists for a supplied room identifier.
/// </summary>
public sealed class RoomNotFoundException : BookingSystemException
{
    public RoomNotFoundException(string roomId)
        : base($"No room was found with the identifier '{roomId}'.") { }
}

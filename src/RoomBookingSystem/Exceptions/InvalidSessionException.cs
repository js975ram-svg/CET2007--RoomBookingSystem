namespace RoomBookingSystem.Exceptions;

/// <summary>
/// Raised when the details supplied for a teaching session are not valid,
/// for example a non-positive cohort size or an end time before the start time.
/// </summary>
public sealed class InvalidSessionException : BookingSystemException
{
    public InvalidSessionException(string message) : base(message) { }
}

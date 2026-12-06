namespace RoomBookingSystem.Exceptions;

/// <summary>
/// Base type for every error this application raises deliberately.
/// Having a common base lets the console layer catch all "expected"
/// application errors in one place without also swallowing genuine bugs.
/// </summary>
public abstract class BookingSystemException : Exception
{
    protected BookingSystemException(string message) : base(message) { }

    protected BookingSystemException(string message, Exception innerException)
        : base(message, innerException) { }
}

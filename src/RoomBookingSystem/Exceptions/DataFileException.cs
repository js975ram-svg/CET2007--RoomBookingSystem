namespace RoomBookingSystem.Exceptions;

/// <summary>
/// Raised when a data file is missing, unreadable, or contains malformed records.
/// The original framework exception is kept as the inner exception so the cause
/// is still available when debugging.
/// </summary>
public sealed class DataFileException : BookingSystemException
{
    public DataFileException(string message) : base(message) { }

    public DataFileException(string message, Exception innerException)
        : base(message, innerException) { }
}

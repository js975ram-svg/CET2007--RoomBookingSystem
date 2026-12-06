namespace RoomBookingSystem.Interfaces;

/// <summary>
/// Writes a line of activity to the system log.
/// The service layer depends on this interface rather than on the concrete
/// file logger, which keeps the unit tests off the file system.
/// </summary>
public interface ILoggerService
{
    void Log(string message);
}

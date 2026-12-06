using RoomBookingSystem.Interfaces;

namespace RoomBookingSystem.Tests;

/// <summary>
/// A test double for <see cref="ILoggerService"/>. Because the service layer
/// depends on the interface rather than on <c>FileLogger</c>, the tests can
/// capture log output in memory and never touch the file system.
/// </summary>
public sealed class InMemoryLogger : ILoggerService
{
    public List<string> Messages { get; } = new();

    public void Log(string message) => Messages.Add(message);
}

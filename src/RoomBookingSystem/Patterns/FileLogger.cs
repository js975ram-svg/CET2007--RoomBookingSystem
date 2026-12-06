using RoomBookingSystem.Interfaces;

namespace RoomBookingSystem.Patterns;

/// <summary>
/// Singleton pattern.
/// <para>
/// Every part of the system appends to one activity log. Allowing several logger
/// objects to hold the same file open invites interleaved or lost writes, so the
/// constructor is private and callers share <see cref="Instance"/>. The instance
/// is created through <see cref="Lazy{T}"/>, which is thread-safe by default and
/// avoids opening the file until something is actually logged.
/// </para>
/// </summary>
public sealed class FileLogger : ILoggerService
{
    /// <summary>Path of the plain-text activity log, relative to the working directory.</summary>
    public const string LogFilePath = "Data/booking-log.txt";

    private static readonly Lazy<FileLogger> LazyInstance = new(() => new FileLogger(LogFilePath));

    private readonly string _path;
    private readonly object _writeLock = new();

    public static FileLogger Instance => LazyInstance.Value;

    private FileLogger(string path)
    {
        _path = path;
    }

    public void Log(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message.Trim()}";

        try
        {
            lock (_writeLock)
            {
                var directory = Path.GetDirectoryName(_path);

                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // AppendAllText creates the file on first use.
                File.AppendAllText(_path, line + Environment.NewLine);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Logging is a secondary concern: if the log cannot be written the
            // application must still work, so the failure is reported and
            // swallowed rather than thrown back to the user's menu action.
            Console.WriteLine($"  (warning: could not write to the log file - {ex.Message})");
        }
    }
}

using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Patterns;
using RoomBookingSystem.Services;
using RoomBookingSystem.UI;

namespace RoomBookingSystem;

/// <summary>
/// Entry point. This class is deliberately kept to composition only: it creates
/// the collaborating objects, hands them to the menu and starts it. All
/// behaviour lives in the service, repository and UI classes.
/// </summary>
public static class Program
{
    private const string RoomsFile = "Data/rooms.json";
    private const string BookingsFile = "Data/bookings.json";

    public static void Main()
    {
        // The single shared logger (Singleton pattern).
        var logger = FileLogger.Instance;

        var dataStore = new JsonDataStore();
        var rooms = new RoomRepository(dataStore, logger, RoomsFile);
        var bookings = new BookingService(dataStore, logger, BookingsFile);

        logger.Log("Application started.");

        try
        {
            new ConsoleMenu(rooms, bookings, logger).Run();
        }
        catch (EndOfInputException)
        {
            // The input stream closed, so there is no user left to prompt.
            // This is an orderly shutdown, not a fault.
            logger.Log("Input stream closed; the application is closing.");
            Console.WriteLine();
            Console.WriteLine("Input ended. Closing the application.");
        }
        catch (Exception ex)
        {
            // A last line of defence. Anything reaching here is an unexpected
            // fault rather than a handled application error, so it is logged
            // with its type to help diagnose it.
            logger.Log($"UNHANDLED {ex.GetType().Name}: {ex.Message}");

            Console.WriteLine();
            Console.WriteLine("The application stopped because of an unexpected error:");
            Console.WriteLine($"  {ex.Message}");
            Console.WriteLine("The details have been written to the log file.");
        }
    }
}

using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Models;

namespace RoomBookingSystem.Patterns;

/// <summary>
/// Factory pattern.
/// <para>
/// The concrete room type is only known at run time, as a string in the data
/// file. This factory is the single place that maps that string onto a class,
/// so the rest of the application works with <see cref="Room"/> and never needs
/// a switch on room type. Supporting a new kind of room means adding one case
/// here and one subclass, and nothing else changes.
/// </para>
/// </summary>
public static class RoomFactory
{
    public static Room Create(RoomRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        // Normalise so "Computer Lab", "computer lab" and "ComputerLab" all match.
        var key = (record.RoomType ?? string.Empty)
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .ToLowerInvariant();

        try
        {
            return key switch
            {
                "standardroom" or "standard" =>
                    new StandardRoom(record.Id, record.Name, record.Capacity, record.Equipment),

                "computerlab" or "lab" =>
                    new ComputerLab(
                        record.Id,
                        record.Name,
                        record.Capacity,
                        record.Equipment,
                        record.Workstations ?? 0),

                "lecturetheatre" or "lecturetheater" =>
                    new LectureTheatre(record.Id, record.Name, record.Capacity, record.Equipment),

                _ => throw new DataFileException(
                    $"Room '{record.Id}' has an unrecognised room type '{record.RoomType}'. " +
                    "Expected Standard Room, Computer Lab or Lecture Theatre.")
            };
        }
        catch (ArgumentException ex)
        {
            // A room constructor rejected the values, e.g. a capacity of zero.
            // Re-presented as a data-file problem, naming the offending record.
            throw new DataFileException(
                $"Room '{record.Id}' in the data file is not valid: {ex.Message}", ex);
        }
    }
}

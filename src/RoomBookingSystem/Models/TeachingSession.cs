using RoomBookingSystem.Exceptions;

namespace RoomBookingSystem.Models;

/// <summary>
/// A teaching session that a member of staff wants to place in a room.
/// All validation happens in the constructor, so an instance of this class
/// can never hold an invalid combination of values.
/// </summary>
public sealed class TeachingSession
{
    private readonly List<string> _requiredEquipment;

    public string ModuleName { get; }
    public int NumberOfStudents { get; }
    public DateOnly Date { get; }
    public TimeOnly StartTime { get; }
    public TimeOnly EndTime { get; }

    public IReadOnlyList<string> RequiredEquipment => _requiredEquipment;

    public TeachingSession(
        string moduleName,
        int numberOfStudents,
        IEnumerable<string>? requiredEquipment,
        DateOnly date,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        if (string.IsNullOrWhiteSpace(moduleName))
        {
            throw new InvalidSessionException("A module name is required for a teaching session.");
        }

        if (numberOfStudents <= 0)
        {
            throw new InvalidSessionException(
                $"The number of students must be greater than zero (received {numberOfStudents}).");
        }

        if (endTime <= startTime)
        {
            throw new InvalidSessionException(
                $"The end time ({endTime:HH\\:mm}) must be later than the start time ({startTime:HH\\:mm}).");
        }

        ModuleName = moduleName.Trim();
        NumberOfStudents = numberOfStudents;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;

        // Copy the incoming values so the caller cannot mutate our list afterwards.
        _requiredEquipment = requiredEquipment is null
            ? new List<string>()
            : new List<string>(requiredEquipment.Where(e => !string.IsNullOrWhiteSpace(e))
                                                .Select(e => e.Trim()));
    }

    /// <summary>
    /// True when this session shares a date with <paramref name="other"/> and the
    /// two time ranges intersect. Touching ranges (09:00-10:00 and 10:00-11:00)
    /// are treated as not overlapping, which is what room scheduling expects.
    /// </summary>
    public bool OverlapsWith(TeachingSession other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return Date == other.Date
               && StartTime < other.EndTime
               && other.StartTime < EndTime;
    }

    public string TimeRange() => $"{StartTime:HH\\:mm}-{EndTime:HH\\:mm}";

    public override string ToString() =>
        $"{ModuleName} ({NumberOfStudents} students) on {Date:yyyy-MM-dd} {TimeRange()}";
}

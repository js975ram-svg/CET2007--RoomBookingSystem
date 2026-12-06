namespace RoomBookingSystem.Models;

/// <summary>
/// A lecture theatre. These are the largest and scarcest rooms on campus, so as
/// well as the shared checks they are reserved for large cohorts: booking a
/// 200-seat theatre for a seminar of 12 wastes the estate.
/// </summary>
public sealed class LectureTheatre : Room
{
    /// <summary>The smallest cohort a lecture theatre may be booked for.</summary>
    public const int MinimumCohortSize = 40;

    public LectureTheatre(string id, string name, int capacity, IEnumerable<string>? equipment)
        : base(id, name, capacity, equipment)
    {
    }

    public override string RoomType => "Lecture Theatre";

    public override SuitabilityResult CheckSuitability(TeachingSession session)
    {
        var result = base.CheckSuitability(session);

        if (session.NumberOfStudents < MinimumCohortSize)
        {
            result.AddFailure(
                $"Lecture theatres are held for cohorts of {MinimumCohortSize} or more; " +
                $"this session has {session.NumberOfStudents} students.");
        }

        return result;
    }
}

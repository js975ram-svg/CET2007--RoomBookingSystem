namespace RoomBookingSystem.Models;

/// <summary>
/// A computer lab. On top of the shared checks, a lab is only suitable when it
/// has at least one workstation per student: a lab with 40 seats but 20 machines
/// cannot host a practical session for 40.
/// </summary>
public sealed class ComputerLab : Room
{
    public int Workstations { get; }

    public ComputerLab(
        string id,
        string name,
        int capacity,
        IEnumerable<string>? equipment,
        int workstations)
        : base(id, name, capacity, equipment)
    {
        if (workstations < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(workstations), workstations, "A lab cannot have a negative number of workstations.");
        }

        Workstations = workstations;
    }

    public override string RoomType => "Computer Lab";

    public override SuitabilityResult CheckSuitability(TeachingSession session)
    {
        // Run the shared rules first, then add the rule specific to labs.
        var result = base.CheckSuitability(session);

        if (Workstations < session.NumberOfStudents)
        {
            result.AddFailure(
                $"The lab has {Workstations} workstations but {session.NumberOfStudents} students are booked.");
        }

        return result;
    }

    public override string ToString() =>
        base.ToString() + $"   ({Workstations} workstations)";
}

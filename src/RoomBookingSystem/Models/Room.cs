namespace RoomBookingSystem.Models;

/// <summary>
/// Base class for every bookable room.
/// <para>
/// The shared suitability rules (capacity and required equipment) live here so
/// that each subclass only has to express what is different about its own type.
/// Subclasses call <c>base.CheckSuitability</c> and then add their extra rules,
/// which is where the polymorphic behaviour of the system comes from.
/// </para>
/// </summary>
public abstract class Room
{
    private readonly List<string> _equipment;

    public string Id { get; }
    public string Name { get; }
    public int Capacity { get; }

    /// <summary>Equipment is exposed read-only so callers cannot modify a room's fit-out.</summary>
    public IReadOnlyList<string> Equipment => _equipment;

    /// <summary>A display name for the concrete room type, supplied by each subclass.</summary>
    public abstract string RoomType { get; }

    protected Room(string id, string name, int capacity, IEnumerable<string>? equipment)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("A room identifier is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A room name is required.", nameof(name));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacity), capacity, "Room capacity must be greater than zero.");
        }

        Id = id.Trim();
        Name = name.Trim();
        Capacity = capacity;

        _equipment = equipment is null
            ? new List<string>()
            : new List<string>(equipment.Where(e => !string.IsNullOrWhiteSpace(e))
                                        .Select(e => e.Trim()));
    }

    /// <summary>Case-insensitive check for a single item of equipment.</summary>
    public bool HasEquipment(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            return true; // Nothing was asked for, so nothing is missing.
        }

        return _equipment.Any(e => string.Equals(e, item.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Applies the rules that every room shares. Subclasses override this,
    /// call the base implementation, and append their own type-specific rules.
    /// </summary>
    public virtual SuitabilityResult CheckSuitability(TeachingSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        var result = new SuitabilityResult();

        if (Capacity < session.NumberOfStudents)
        {
            result.AddFailure(
                $"Capacity is {Capacity} but {session.NumberOfStudents} students need a place.");
        }

        foreach (var required in session.RequiredEquipment)
        {
            if (!HasEquipment(required))
            {
                result.AddFailure($"Required equipment is missing: {required}.");
            }
        }

        return result;
    }

    public string EquipmentList() =>
        _equipment.Count == 0 ? "none recorded" : string.Join(", ", _equipment);

    public override string ToString()
    {
        // Long names are trimmed so the columns stay aligned with the header
        // that ConsoleMenu prints above them.
        var name = Name.Length <= 26 ? Name : Name[..23] + "...";

        return $"{Id,-6} {name,-26} {RoomType,-16} {Capacity,4}   {EquipmentList()}";
    }
}

namespace RoomBookingSystem.Patterns;

/// <summary>
/// A flat data-transfer object matching one entry in rooms.json.
/// <para>
/// JSON cannot express which subclass of <c>Room</c> a record represents, so the
/// file is read into these plain records first and <see cref="RoomFactory"/>
/// turns each one into the correct room type. Keeping the file format separate
/// from the domain model also means a change to the JSON layout does not ripple
/// through the rest of the application.
/// </para>
/// </summary>
public sealed class RoomRecord
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>"Standard Room", "Computer Lab" or "Lecture Theatre".</summary>
    public string RoomType { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public List<string> Equipment { get; set; } = new();

    /// <summary>Only meaningful for a computer lab; null for other room types.</summary>
    public int? Workstations { get; set; }
}

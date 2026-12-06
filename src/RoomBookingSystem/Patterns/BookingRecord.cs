namespace RoomBookingSystem.Patterns;

/// <summary>
/// A flat data-transfer object matching one entry in bookings.json.
/// <para>
/// The date and times are deliberately held as strings. They arrive from a file
/// that may have been edited by hand, so the application parses and validates
/// them itself and can report a malformed value clearly instead of letting the
/// deserialiser throw an error that names no record.
/// </para>
/// </summary>
public sealed class BookingRecord
{
    public string BookingId { get; set; } = string.Empty;

    public string RoomId { get; set; } = string.Empty;

    public string ModuleName { get; set; } = string.Empty;

    public int NumberOfStudents { get; set; }

    public List<string> RequiredEquipment { get; set; } = new();

    /// <summary>Expected format yyyy-MM-dd.</summary>
    public string Date { get; set; } = string.Empty;

    /// <summary>Expected format HH:mm.</summary>
    public string StartTime { get; set; } = string.Empty;

    /// <summary>Expected format HH:mm.</summary>
    public string EndTime { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}

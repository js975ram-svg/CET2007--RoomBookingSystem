namespace RoomBookingSystem.Models;

/// <summary>
/// The outcome of checking a room against a teaching session.
/// Rather than returning a bare bool, this carries the reasons a room was
/// rejected so the console can explain the decision to the user.
/// </summary>
public sealed class SuitabilityResult
{
    private readonly List<string> _failures = new();

    /// <summary>Reasons the room is not suitable. Empty when the room passes.</summary>
    public IReadOnlyList<string> Failures => _failures;

    public bool IsSuitable => _failures.Count == 0;

    public void AddFailure(string reason)
    {
        if (!string.IsNullOrWhiteSpace(reason))
        {
            _failures.Add(reason.Trim());
        }
    }

    /// <summary>A single human-readable line describing the outcome.</summary>
    public string Describe() =>
        IsSuitable ? "Suitable" : string.Join(" ", _failures);
}

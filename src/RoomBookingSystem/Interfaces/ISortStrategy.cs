namespace RoomBookingSystem.Interfaces;

/// <summary>
/// One interchangeable sort order (the Strategy pattern).
/// The menu picks a strategy at run time and the calling code never changes.
/// </summary>
/// <typeparam name="T">The type of item being sorted.</typeparam>
public interface ISortStrategy<T>
{
    /// <summary>A label shown in the menu, e.g. "Capacity (low to high)".</summary>
    string Description { get; }

    /// <summary>Returns a new sorted list, leaving the supplied list untouched.</summary>
    List<T> Sort(IReadOnlyList<T> items);
}

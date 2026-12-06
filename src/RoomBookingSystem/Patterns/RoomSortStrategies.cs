using RoomBookingSystem.Algorithms;
using RoomBookingSystem.Interfaces;
using RoomBookingSystem.Models;

namespace RoomBookingSystem.Patterns;

/// <summary>
/// Strategy pattern: capacity, ascending.
/// <para>
/// Each strategy supplies only the rule for comparing two rooms and hands the
/// actual work to the hand-written insertion sort. The menu holds a list of
/// <see cref="ISortStrategy{T}"/> and calls Sort without knowing which order it
/// selected, so a new sort order can be added without touching the menu code.
/// </para>
/// </summary>
public sealed class SortByCapacityAscending : ISortStrategy<Room>
{
    public string Description => "Capacity (smallest first)";

    public List<Room> Sort(IReadOnlyList<Room> items) =>
        SortAlgorithms.InsertionSort(items, (left, right) => left.Capacity.CompareTo(right.Capacity));
}

/// <summary>Strategy pattern: capacity, descending.</summary>
public sealed class SortByCapacityDescending : ISortStrategy<Room>
{
    public string Description => "Capacity (largest first)";

    public List<Room> Sort(IReadOnlyList<Room> items) =>
        SortAlgorithms.InsertionSort(items, (left, right) => right.Capacity.CompareTo(left.Capacity));
}

/// <summary>Strategy pattern: room name, A to Z.</summary>
public sealed class SortByName : ISortStrategy<Room>
{
    public string Description => "Name (A to Z)";

    public List<Room> Sort(IReadOnlyList<Room> items) =>
        SortAlgorithms.InsertionSort(
            items,
            (left, right) => string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase));
}

/// <summary>
/// Strategy pattern: room identifier, A to Z.
/// This order is also a precondition for the binary search, which is why it is
/// applied before searching by identifier.
/// </summary>
public sealed class SortById : ISortStrategy<Room>
{
    public string Description => "Room ID (A to Z)";

    public List<Room> Sort(IReadOnlyList<Room> items) =>
        SortAlgorithms.InsertionSort(
            items,
            (left, right) => string.Compare(left.Id, right.Id, StringComparison.OrdinalIgnoreCase));
}

/// <summary>Strategy pattern: room type, then capacity within each type.</summary>
public sealed class SortByRoomType : ISortStrategy<Room>
{
    public string Description => "Room type, then capacity";

    public List<Room> Sort(IReadOnlyList<Room> items) =>
        SortAlgorithms.InsertionSort(items, (left, right) =>
        {
            var byType = string.Compare(left.RoomType, right.RoomType, StringComparison.OrdinalIgnoreCase);
            return byType != 0 ? byType : left.Capacity.CompareTo(right.Capacity);
        });
}

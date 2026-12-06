using RoomBookingSystem.Models;

namespace RoomBookingSystem.Algorithms;

/// <summary>
/// Search routines written out by hand so the logic is explicit and unit testable.
/// </summary>
public static class SearchAlgorithms
{
    /// <summary>
    /// Binary search over rooms ordered by identifier. Halves the search range on
    /// each step, giving O(log n), but it is only correct on a list that is
    /// already sorted by Id, so the caller must sort first.
    /// </summary>
    /// <returns>The matching room, or null when no room has that identifier.</returns>
    public static Room? BinarySearchById(IReadOnlyList<Room> roomsSortedById, string id)
    {
        ArgumentNullException.ThrowIfNull(roomsSortedById);

        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        var target = id.Trim();
        var low = 0;
        var high = roomsSortedById.Count - 1;

        while (low <= high)
        {
            // Written this way rather than (low + high) / 2 so the midpoint
            // cannot overflow on a very large list.
            var middle = low + ((high - low) / 2);

            var comparison = string.Compare(
                roomsSortedById[middle].Id, target, StringComparison.OrdinalIgnoreCase);

            if (comparison == 0)
            {
                return roomsSortedById[middle];
            }

            if (comparison < 0)
            {
                low = middle + 1;   // Target is in the upper half.
            }
            else
            {
                high = middle - 1;  // Target is in the lower half.
            }
        }

        return null;
    }

    /// <summary>
    /// Linear search for rooms whose name contains the supplied text. A linear
    /// scan is the right choice here: the data is unsorted with respect to the
    /// search term and a partial match can appear anywhere, so every element has
    /// to be examined. O(n).
    /// </summary>
    public static List<Room> LinearSearchByName(IReadOnlyList<Room> rooms, string nameFragment)
    {
        ArgumentNullException.ThrowIfNull(rooms);

        var matches = new List<Room>();

        if (string.IsNullOrWhiteSpace(nameFragment))
        {
            return matches;
        }

        var fragment = nameFragment.Trim();

        foreach (var room in rooms)
        {
            if (room.Name.Contains(fragment, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(room);
            }
        }

        return matches;
    }
}

namespace RoomBookingSystem.Algorithms;

/// <summary>
/// Sorting written out by hand rather than delegating to List.Sort or LINQ's
/// OrderBy, so that the algorithm itself is visible and testable.
/// </summary>
public static class SortAlgorithms
{
    /// <summary>
    /// Insertion sort. Walks the list from left to right and slides each value
    /// backwards past any larger value until it sits in the right place.
    /// Stable, and O(n) on data that is already nearly ordered, which suits the
    /// small room lists this system works with. Worst case is O(n^2).
    /// </summary>
    /// <param name="items">The source list; it is not modified.</param>
    /// <param name="comparison">
    /// Returns a negative number when the first argument sorts before the second.
    /// </param>
    /// <returns>A new, sorted list.</returns>
    public static List<T> InsertionSort<T>(IReadOnlyList<T> items, Comparison<T> comparison)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(comparison);

        // Work on a copy so callers keep their original ordering.
        var sorted = new List<T>(items);

        for (var i = 1; i < sorted.Count; i++)
        {
            var current = sorted[i];
            var j = i - 1;

            // Shift every element that belongs after 'current' one place right.
            while (j >= 0 && comparison(sorted[j], current) > 0)
            {
                sorted[j + 1] = sorted[j];
                j--;
            }

            sorted[j + 1] = current;
        }

        return sorted;
    }
}

using RoomBookingSystem.Algorithms;
using RoomBookingSystem.Models;
using RoomBookingSystem.Patterns;
using Xunit;

namespace RoomBookingSystem.Tests;

/// <summary>
/// Tests for the hand-written sort and search routines.
/// </summary>
public class AlgorithmTests
{
    private static List<Room> SampleRooms() => new()
    {
        new StandardRoom("CS205", "Prospect Seminar Room", 18, new[] { "Whiteboard" }),
        new LectureTheatre("LT001", "Main Lecture Theatre", 220, new[] { "Projector" }),
        new ComputerLab("LAB01", "Programming Lab A", 32, new[] { "Visual Studio" }, 32),
        new StandardRoom("CS101", "Informatics 101", 30, new[] { "Projector" })
    };

    [Fact]
    public void InsertionSort_OrdersRoomsByCapacityAscending()
    {
        var sorted = new SortByCapacityAscending().Sort(SampleRooms());

        Assert.Equal(new[] { 18, 30, 32, 220 }, sorted.Select(r => r.Capacity));
    }

    [Fact]
    public void InsertionSort_OrdersRoomsByCapacityDescending()
    {
        var sorted = new SortByCapacityDescending().Sort(SampleRooms());

        Assert.Equal(new[] { 220, 32, 30, 18 }, sorted.Select(r => r.Capacity));
    }

    [Fact]
    public void InsertionSort_LeavesTheSourceListUnchanged()
    {
        var rooms = SampleRooms();
        var originalOrder = rooms.Select(r => r.Id).ToList();

        new SortByCapacityAscending().Sort(rooms);

        Assert.Equal(originalOrder, rooms.Select(r => r.Id));
    }

    [Fact]
    public void InsertionSort_HandlesAnEmptyList()
    {
        var sorted = SortAlgorithms.InsertionSort<int>(
            new List<int>(), (left, right) => left.CompareTo(right));

        Assert.Empty(sorted);
    }

    [Fact]
    public void InsertionSort_IsCorrectOnAlreadySortedData()
    {
        var input = new List<int> { 1, 2, 3, 4, 5 };

        var sorted = SortAlgorithms.InsertionSort(input, (left, right) => left.CompareTo(right));

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, sorted);
    }

    [Fact]
    public void BinarySearch_FindsARoomByIdentifier()
    {
        // Binary search is only valid on sorted input, so the list is ordered first.
        var sortedById = new SortById().Sort(SampleRooms());

        var found = SearchAlgorithms.BinarySearchById(sortedById, "LAB01");

        Assert.NotNull(found);
        Assert.Equal("Programming Lab A", found!.Name);
    }

    [Fact]
    public void BinarySearch_IsCaseInsensitive()
    {
        var sortedById = new SortById().Sort(SampleRooms());

        var found = SearchAlgorithms.BinarySearchById(sortedById, "lab01");

        Assert.NotNull(found);
        Assert.Equal("LAB01", found!.Id);
    }

    [Fact]
    public void BinarySearch_ReturnsNull_WhenNoRoomMatches()
    {
        var sortedById = new SortById().Sort(SampleRooms());

        var found = SearchAlgorithms.BinarySearchById(sortedById, "ZZ999");

        Assert.Null(found);
    }

    [Fact]
    public void LinearSearch_FindsRoomsByPartialName()
    {
        var matches = SearchAlgorithms.LinearSearchByName(SampleRooms(), "lab");

        Assert.Single(matches);
        Assert.Equal("LAB01", matches[0].Id);
    }

    [Fact]
    public void LinearSearch_ReturnsEmpty_WhenNothingMatches()
    {
        var matches = SearchAlgorithms.LinearSearchByName(SampleRooms(), "swimming pool");

        Assert.Empty(matches);
    }
}

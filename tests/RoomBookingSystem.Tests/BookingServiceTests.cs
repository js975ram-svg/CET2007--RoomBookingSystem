using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Services;
using Xunit;

namespace RoomBookingSystem.Tests;

/// <summary>
/// Tests for the booking rules: a booking is only created when the room is
/// suitable and the slot is free.
/// </summary>
public class BookingServiceTests
{
    /// <summary>
    /// Builds a service wired to an in-memory logger. The file paths are never
    /// used because no test calls Load or Save.
    /// </summary>
    private static BookingService CreateService() =>
        new(new JsonDataStore(), new InMemoryLogger(), "unused-in-tests.json");

    [Fact]
    public void CreateBooking_Succeeds_WhenTheRoomIsSuitableAndFree()
    {
        var service = CreateService();
        var lab = TestData.Lab(capacity: 32, workstations: 32, equipment: new[] { "Visual Studio" });
        var session = TestData.Session(students: 28, equipment: new[] { "Visual Studio" });

        var booking = service.CreateBooking(lab, session);

        Assert.Equal("LAB01", booking.RoomId);
        Assert.Equal(1, service.Count);
        Assert.StartsWith("BK", booking.BookingId);
    }

    [Fact]
    public void CreateBooking_Throws_WhenTheRoomIsNotSuitable()
    {
        var service = CreateService();
        var lab = TestData.Lab(capacity: 40, workstations: 20, equipment: new[] { "Visual Studio" });
        var session = TestData.Session(students: 35, equipment: new[] { "Visual Studio" });

        Assert.Throws<RoomUnsuitableException>(() => { _ = service.CreateBooking(lab, session); });

        // A rejected booking must not be recorded.
        Assert.Equal(0, service.Count);
    }

    [Fact]
    public void CreateBooking_Throws_WhenAnExistingBookingOverlaps()
    {
        var service = CreateService();
        var room = TestData.StandardRoom(30, new[] { "Projector" });

        service.CreateBooking(room, TestData.Session(students: 25, start: "09:00", end: "11:00"));

        // 10:00-12:00 runs into the 09:00-11:00 booking already held.
        var clashing = TestData.Session(students: 25, start: "10:00", end: "12:00");

        var exception = Assert.Throws<BookingConflictException>(
            () => { _ = service.CreateBooking(room, clashing); });

        Assert.Contains("already booked", exception.Message);
        Assert.Equal(1, service.Count);
    }

    [Fact]
    public void CreateBooking_Succeeds_WhenSlotsOnlyTouch()
    {
        var service = CreateService();
        var room = TestData.StandardRoom(30, new[] { "Projector" });

        service.CreateBooking(room, TestData.Session(students: 25, start: "09:00", end: "11:00"));

        // A session starting exactly when the previous one ends is not a clash.
        var backToBack = TestData.Session(students: 25, start: "11:00", end: "13:00");

        var booking = service.CreateBooking(room, backToBack);

        Assert.Equal(2, service.Count);
        Assert.NotNull(booking);
    }

    [Fact]
    public void CreateBooking_Succeeds_WhenTheSameTimeIsOnADifferentDate()
    {
        var service = CreateService();
        var room = TestData.StandardRoom(30, new[] { "Projector" });

        service.CreateBooking(room, TestData.Session(students: 25, start: "09:00", end: "11:00"));

        var nextDay = TestData.Session(
            students: 25, start: "09:00", end: "11:00", date: TestData.Monday.AddDays(1));

        service.CreateBooking(room, nextDay);

        Assert.Equal(2, service.Count);
    }

    [Fact]
    public void BookingIdentifiers_AreUniqueAndSequential()
    {
        var service = CreateService();
        var room = TestData.StandardRoom(30, new[] { "Projector" });

        var first = service.CreateBooking(room, TestData.Session(students: 25, start: "09:00", end: "10:00"));
        var second = service.CreateBooking(room, TestData.Session(students: 25, start: "10:00", end: "11:00"));

        Assert.Equal("BK0001", first.BookingId);
        Assert.Equal("BK0002", second.BookingId);
    }
}

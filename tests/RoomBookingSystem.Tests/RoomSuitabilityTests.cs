using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Models;
using Xunit;

namespace RoomBookingSystem.Tests;

/// <summary>
/// Tests for the suitability rules. These matter because the rules differ by
/// room type, which is where the polymorphic behaviour of the system lives.
/// </summary>
public class RoomSuitabilityTests
{
    [Fact]
    public void StandardRoom_IsSuitable_WhenCapacityAndEquipmentAreMet()
    {
        var room = TestData.StandardRoom(30, new[] { "Projector", "Whiteboard" });
        var session = TestData.Session(students: 25, equipment: new[] { "Projector" });

        var result = room.CheckSuitability(session);

        Assert.True(result.IsSuitable);
        Assert.Empty(result.Failures);
    }

    [Fact]
    public void Room_IsNotSuitable_WhenCapacityIsBelowCohortSize()
    {
        var room = TestData.StandardRoom(20, new[] { "Projector" });
        var session = TestData.Session(students: 25);

        var result = room.CheckSuitability(session);

        Assert.False(result.IsSuitable);
        Assert.Contains(result.Failures, f => f.Contains("Capacity is 20"));
    }

    [Fact]
    public void Room_IsNotSuitable_WhenRequiredEquipmentIsMissing()
    {
        var room = TestData.StandardRoom(30, new[] { "Whiteboard" });
        var session = TestData.Session(students: 20, equipment: new[] { "Projector" });

        var result = room.CheckSuitability(session);

        Assert.False(result.IsSuitable);
        Assert.Contains(result.Failures, f => f.Contains("Projector"));
    }

    [Fact]
    public void EquipmentMatching_IgnoresCase()
    {
        var room = TestData.StandardRoom(30, new[] { "projector" });
        var session = TestData.Session(students: 20, equipment: new[] { "PROJECTOR" });

        var result = room.CheckSuitability(session);

        Assert.True(result.IsSuitable);
    }

    [Fact]
    public void ComputerLab_IsNotSuitable_WhenWorkstationsAreFewerThanStudents()
    {
        // The seats are sufficient but the machines are not: this is the rule a
        // plain capacity check would miss.
        var lab = TestData.Lab(capacity: 40, workstations: 20, equipment: new[] { "Visual Studio" });
        var session = TestData.Session(students: 35, equipment: new[] { "Visual Studio" });

        var result = lab.CheckSuitability(session);

        Assert.False(result.IsSuitable);
        Assert.Contains(result.Failures, f => f.Contains("20 workstations"));
    }

    [Fact]
    public void ComputerLab_IsSuitable_WhenThereIsAWorkstationPerStudent()
    {
        var lab = TestData.Lab(capacity: 32, workstations: 32, equipment: new[] { "Visual Studio" });
        var session = TestData.Session(students: 28, equipment: new[] { "Visual Studio" });

        var result = lab.CheckSuitability(session);

        Assert.True(result.IsSuitable);
    }

    [Fact]
    public void LectureTheatre_IsNotSuitable_ForASmallCohort()
    {
        var theatre = TestData.Theatre(capacity: 220, equipment: new[] { "Projector" });
        var session = TestData.Session(students: 12, equipment: new[] { "Projector" });

        var result = theatre.CheckSuitability(session);

        Assert.False(result.IsSuitable);
        Assert.Contains(result.Failures, f => f.Contains($"{LectureTheatre.MinimumCohortSize}"));
    }

    [Fact]
    public void Room_RejectsAZeroCapacityAtConstruction()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => { _ = new StandardRoom("CS999", "Broken Room", 0, Array.Empty<string>()); });
    }

    [Fact]
    public void TeachingSession_RejectsAnEndTimeBeforeTheStartTime()
    {
        var exception = Assert.Throws<InvalidSessionException>(
            () => { _ = TestData.Session(start: "14:00", end: "12:00"); });

        Assert.Contains("later than the start time", exception.Message);
    }

    [Fact]
    public void TeachingSession_RejectsANonPositiveCohortSize()
    {
        Assert.Throws<InvalidSessionException>(() => { _ = TestData.Session(students: 0); });
    }
}

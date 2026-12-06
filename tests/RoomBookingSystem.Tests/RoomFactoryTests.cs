using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Models;
using RoomBookingSystem.Patterns;
using Xunit;

namespace RoomBookingSystem.Tests;

/// <summary>
/// Tests for the factory that turns a flat JSON record into the correct room
/// subclass. If this mapping is wrong the whole suitability system silently
/// applies the wrong rules, so it is worth testing directly.
/// </summary>
public class RoomFactoryTests
{
    private static RoomRecord Record(string roomType, int? workstations = null) => new()
    {
        Id = "R001",
        Name = "Test Room",
        RoomType = roomType,
        Capacity = 50,
        Equipment = new List<string> { "Projector" },
        Workstations = workstations
    };

    [Theory]
    [InlineData("Standard Room", typeof(StandardRoom))]
    [InlineData("Computer Lab", typeof(ComputerLab))]
    [InlineData("Lecture Theatre", typeof(LectureTheatre))]
    public void Create_ReturnsTheMatchingRoomType(string roomType, Type expected)
    {
        var room = RoomFactory.Create(Record(roomType, workstations: 50));

        Assert.IsType(expected, room);
    }

    [Theory]
    [InlineData("computer lab")]
    [InlineData("ComputerLab")]
    [InlineData("COMPUTER-LAB")]
    public void Create_IgnoresCaseSpacingAndHyphens(string roomType)
    {
        var room = RoomFactory.Create(Record(roomType, workstations: 50));

        Assert.IsType<ComputerLab>(room);
    }

    [Fact]
    public void Create_CarriesTheWorkstationCountOntoTheLab()
    {
        var room = RoomFactory.Create(Record("Computer Lab", workstations: 24));

        var lab = Assert.IsType<ComputerLab>(room);
        Assert.Equal(24, lab.Workstations);
    }

    [Fact]
    public void Create_Throws_ForAnUnknownRoomType()
    {
        var exception = Assert.Throws<DataFileException>(
            () => { _ = RoomFactory.Create(Record("Swimming Pool")); });

        Assert.Contains("unrecognised room type", exception.Message);
    }

    [Fact]
    public void Create_Throws_AndNamesTheRoom_WhenTheRecordIsInvalid()
    {
        var record = Record("Standard Room");
        record.Capacity = 0;

        var exception = Assert.Throws<DataFileException>(() => { _ = RoomFactory.Create(record); });

        Assert.Contains("R001", exception.Message);
    }
}

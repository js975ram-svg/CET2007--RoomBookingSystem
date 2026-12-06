using RoomBookingSystem.Models;

namespace RoomBookingSystem.Tests;

/// <summary>
/// Shared builders so each test states only the values it actually cares about.
/// </summary>
public static class TestData
{
    public static readonly DateOnly Monday = new(2027, 1, 18);

    public static TeachingSession Session(
        int students = 20,
        IEnumerable<string>? equipment = null,
        string start = "09:00",
        string end = "11:00",
        DateOnly? date = null,
        string moduleName = "CET2007 Systems Design and Development") =>
        new(
            moduleName,
            students,
            equipment,
            date ?? Monday,
            TimeOnly.Parse(start),
            TimeOnly.Parse(end));

    public static StandardRoom StandardRoom(int capacity = 30, IEnumerable<string>? equipment = null) =>
        new("CS101", "Informatics 101", capacity, equipment);

    public static ComputerLab Lab(
        int capacity = 32,
        int workstations = 32,
        IEnumerable<string>? equipment = null) =>
        new("LAB01", "Programming Lab A", capacity, equipment, workstations);

    public static LectureTheatre Theatre(int capacity = 220, IEnumerable<string>? equipment = null) =>
        new("LT001", "Main Lecture Theatre", capacity, equipment);
}

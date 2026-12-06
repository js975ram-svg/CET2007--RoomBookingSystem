using RoomBookingSystem.Exceptions;
using RoomBookingSystem.Patterns;
using RoomBookingSystem.Services;
using Xunit;

namespace RoomBookingSystem.Tests;

/// <summary>
/// Tests for file handling. These cover the failure cases the brief calls for:
/// a missing file and a file whose contents are malformed.
/// </summary>
public class JsonDataStoreTests : IDisposable
{
    private readonly string _tempFolder;
    private readonly JsonDataStore _store = new();

    public JsonDataStoreTests()
    {
        _tempFolder = Path.Combine(Path.GetTempPath(), "RoomBookingTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempFolder);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempFolder))
        {
            Directory.Delete(_tempFolder, recursive: true);
        }
    }

    private string PathFor(string fileName) => Path.Combine(_tempFolder, fileName);

    [Fact]
    public void Load_Throws_WhenTheFileIsMissing()
    {
        var exception = Assert.Throws<DataFileException>(
            () => { _ = _store.Load<RoomRecord>(PathFor("does-not-exist.json")); });

        Assert.Contains("could not be found", exception.Message);
    }

    [Fact]
    public void Load_Throws_WhenTheFileIsMalformed()
    {
        var path = PathFor("broken.json");
        File.WriteAllText(path, "[ { \"id\": \"CS101\", ");   // Truncated on purpose.

        var exception = Assert.Throws<DataFileException>(() => { _ = _store.Load<RoomRecord>(path); });

        Assert.Contains("not valid JSON", exception.Message);
    }

    [Fact]
    public void Load_ReturnsAnEmptyList_WhenTheFileIsEmpty()
    {
        var path = PathFor("empty.json");
        File.WriteAllText(path, string.Empty);

        var records = _store.Load<RoomRecord>(path);

        Assert.Empty(records);
    }

    [Fact]
    public void SaveThenLoad_PreservesTheRecords()
    {
        var path = PathFor("rooms.json");

        var original = new List<RoomRecord>
        {
            new() { Id = "LAB01", Name = "Programming Lab A", RoomType = "Computer Lab",
                    Capacity = 32, Equipment = new List<string> { "Visual Studio" }, Workstations = 32 }
        };

        _store.Save(path, original);
        var reloaded = _store.Load<RoomRecord>(path);

        Assert.Single(reloaded);
        Assert.Equal("LAB01", reloaded[0].Id);
        Assert.Equal(32, reloaded[0].Workstations);
        Assert.Equal("Visual Studio", reloaded[0].Equipment[0]);
    }
}

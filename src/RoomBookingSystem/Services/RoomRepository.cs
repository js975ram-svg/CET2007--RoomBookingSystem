using RoomBookingSystem.Algorithms;
using RoomBookingSystem.Interfaces;
using RoomBookingSystem.Models;
using RoomBookingSystem.Patterns;

namespace RoomBookingSystem.Services;

/// <summary>
/// Repository pattern: the in-memory collection of rooms, plus the code that
/// loads them from and saves them to JSON. Keeping data access here means the
/// booking logic never touches a file path.
/// </summary>
public sealed class RoomRepository : IRepository<Room>
{
    private readonly List<Room> _rooms = new();
    private readonly JsonDataStore _dataStore;
    private readonly ILoggerService _logger;
    private readonly string _path;

    public RoomRepository(JsonDataStore dataStore, ILoggerService logger, string path)
    {
        ArgumentNullException.ThrowIfNull(dataStore);
        ArgumentNullException.ThrowIfNull(logger);

        _dataStore = dataStore;
        _logger = logger;
        _path = path;
    }

    public int Count => _rooms.Count;

    public IReadOnlyList<Room> GetAll() => _rooms;

    /// <summary>
    /// Finds a room by identifier using the hand-written binary search. The list
    /// is sorted by Id first because binary search requires ordered input.
    /// </summary>
    public Room? GetById(string id)
    {
        var sortedById = new SortById().Sort(_rooms);
        return SearchAlgorithms.BinarySearchById(sortedById, id);
    }

    /// <summary>Finds rooms whose name contains the supplied text (linear search).</summary>
    public List<Room> FindByName(string nameFragment) =>
        SearchAlgorithms.LinearSearchByName(_rooms, nameFragment);

    public void Add(Room item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _rooms.Add(item);
    }

    /// <summary>
    /// Replaces the in-memory rooms with the contents of the JSON file.
    /// Each record goes through <see cref="RoomFactory"/> so it becomes the
    /// correct room subclass.
    /// </summary>
    public void Load()
    {
        var records = _dataStore.Load<RoomRecord>(_path);

        _rooms.Clear();

        foreach (var record in records)
        {
            // A bad record raises a DataFileException naming the room, which the
            // console layer reports; loading stops rather than carrying on with
            // a half-populated room list.
            _rooms.Add(RoomFactory.Create(record));
        }

        _logger.Log($"Loaded {_rooms.Count} rooms from {_path}.");
    }

    /// <summary>Writes the current rooms back to JSON.</summary>
    public void Save()
    {
        var records = new List<RoomRecord>();

        foreach (var room in _rooms)
        {
            records.Add(new RoomRecord
            {
                Id = room.Id,
                Name = room.Name,
                RoomType = room.RoomType,
                Capacity = room.Capacity,
                Equipment = new List<string>(room.Equipment),
                Workstations = room is ComputerLab lab ? lab.Workstations : null
            });
        }

        _dataStore.Save(_path, records);
        _logger.Log($"Saved {records.Count} rooms to {_path}.");
    }
}

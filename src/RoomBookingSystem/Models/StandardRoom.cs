namespace RoomBookingSystem.Models;

/// <summary>
/// An ordinary teaching room. It adds no rules of its own, so it inherits the
/// shared capacity and equipment checks from <see cref="Room"/> unchanged.
/// </summary>
public sealed class StandardRoom : Room
{
    public StandardRoom(string id, string name, int capacity, IEnumerable<string>? equipment)
        : base(id, name, capacity, equipment)
    {
    }

    public override string RoomType => "Standard Room";
}

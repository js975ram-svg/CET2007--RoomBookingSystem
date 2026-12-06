namespace RoomBookingSystem.Interfaces;

/// <summary>
/// A small generic repository contract. Using a generic interface means the
/// same abstraction serves rooms and bookings without duplicating code, and it
/// lets the service layer depend on behaviour rather than on a concrete store.
/// </summary>
/// <typeparam name="T">The entity type held by the repository.</typeparam>
public interface IRepository<T>
{
    IReadOnlyList<T> GetAll();

    T? GetById(string id);

    void Add(T item);

    int Count { get; }
}

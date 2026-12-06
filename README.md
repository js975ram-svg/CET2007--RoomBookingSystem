University Room Booking System

A console application in C# that helps university staff find a suitable room for
a teaching session and manage room bookings. Written for CET2007 Systems Design
and Development, Scenario 3.

What it does

Staff describe a teaching session - module, cohort size, equipment needed, date
and times - and the system reports which rooms can host it and why the others
cannot. A booking is only created when the room satisfies every rule and the
slot is free.

Menu options:

| Option | Behaviour |
| ------ | --------- |
| 1. View all rooms | Lists every room with its type, capacity and equipment. |
| 2. Check room suitability | Tests one session against all rooms and explains each rejection. |
| 3. Create a booking | Validates suitability and clashes, then saves the booking. |
| 4. Search rooms | By room ID (binary search) or by name (linear search). |
| 5. Sort rooms | Five sort orders, all using a hand-written insertion sort. |
| 6. View bookings | Lists existing bookings with their room names. |
| 7. Save and exit | Writes rooms and bookings back to JSON. |

How to run it

Requires Visual Studio 2026 with the .NET 10 SDK.

1. Open `RoomBookingSystem.slnx` in Visual Studio 2026.
2. Set `RoomBookingSystem` as the startup project.
3. Press F5.

To run the tests: **Test > Run All Tests** (or `dotnet test` from the solution
folder). There are 35 test methods across five test classes, which xUnit expands to 39 test cases (three are data-driven `[Theory]` tests).

The application reads and writes three files in the `Data` folder beside the
executable:

- `rooms.json` - the room estate
- `bookings.json` - existing bookings
- `booking-log.txt` - the activity log, appended as the system runs

Room types and their rules

Every room is checked for enough capacity and for the equipment the session
needs. Each room type then adds its own rule, which is what makes the
suitability check polymorphic:

- **Standard Room** - no additional rule.
- **Computer Lab** - needs at least one workstation per student. `LAB02` in the
  sample data has 40 seats but only 20 machines, so it fails a practical session
  for 35 students that a capacity-only check would have allowed.
- **Lecture Theatre** - reserved for cohorts of 40 or more, so the largest rooms
  are not consumed by small seminars.

Design choices

Structure

```
src/RoomBookingSystem/
  Program.cs          composition only: builds the objects and starts the menu
  Models/             Room (abstract) + three subclasses, TeachingSession, Booking
  Interfaces/         IRepository<T>, ILoggerService, ISortStrategy<T>
  Patterns/           RoomFactory, FileLogger, sort strategies, JSON records
  Services/           JsonDataStore, RoomRepository, BookingService
  Algorithms/         InsertionSort, BinarySearchById, LinearSearchByName
  Exceptions/         one exception type per failure the system raises on purpose
  UI/                 ConsoleMenu, ConsoleInput
```

`Program.cs` holds no behaviour. The console layer never touches a file path and
the booking rules never touch `Console`, which is what makes `BookingService`
testable without any test double for the console.

Design patterns

| Pattern | Where | Why |
| ------- | ----- | --- |
| **Factory** | `RoomFactory` | JSON cannot say which subclass a record is. The factory is the one place that maps the `roomType` string onto a class, so nothing else needs a switch on room type. Adding a room type means one case here and one subclass. |
| **Singleton** | `FileLogger` | Every part of the system appends to one log file. Several logger objects holding the same file open risks interleaved or lost writes, so the constructor is private and callers share `Instance`. Created through `Lazy<T>`, which is thread-safe and defers opening the file. |
| **Strategy** | `ISortStrategy<Room>` and its five implementations | Each strategy supplies only a comparison rule and delegates to the shared insertion sort. `ConsoleMenu` holds a list of strategies and calls `Sort` without knowing which one it picked, so a new sort order needs no change to the menu. |
| **Repository** | `RoomRepository` | Separates data access from booking logic. The service layer asks for rooms; it does not know they came from a file. |

Algorithms

**Insertion sort** (`SortAlgorithms.InsertionSort`) is written out by hand rather
than calling `List.Sort` or `OrderBy`. It is stable and runs in O(n) on data that
is already nearly ordered, which fits a room list that changes rarely. Worst case
is O(n^2), acceptable at this scale - a university has tens of rooms, not
millions. It returns a new list so the caller keeps its own ordering.

**Binary search** (`SearchAlgorithms.BinarySearchById`) halves the range each
step for O(log n), but is only correct on input sorted by ID, so
`RoomRepository.GetById` applies `SortById` before searching. The midpoint is
calculated as `low + ((high - low) / 2)` rather than `(low + high) / 2` so it
cannot overflow.

**Linear search** (`SearchAlgorithms.LinearSearchByName`) is the right choice for
name matching: the data is unsorted with respect to the search term and a partial
match can appear anywhere, so every element has to be examined. O(n).

Error handling

Every failure the application raises deliberately derives from
`BookingSystemException`, so `ConsoleMenu.Run` catches that one base type and a
bad input or data problem never ends the program. Framework exceptions are
translated at the boundary: `JsonDataStore` turns `JsonException`, `IOException`
and `UnauthorizedAccessException` into a `DataFileException` that names the file
and says what is wrong.

Failures are handled at the level that can decide what to do about them:

- **Missing or malformed `rooms.json`** - fatal. Without rooms there is nothing
  the system can do, so it reports the problem and closes.
- **Missing or malformed `bookings.json`** - not fatal. The system starts with an
  empty booking list.
- **One bad booking record** - reported as a warning and skipped. A single bad
  row in a booking history should not stop the application from starting.
- **A log write that fails** - reported and swallowed. Logging is secondary; the
  booking still succeeds.
- **A save that fails after a valid booking** - the booking stays in memory and
  the user is warned the write did not happen.

`ConsoleInput` re-prompts until the value entered is usable, so no menu action
repeats input validation.

Testing

35 test methods in `tests/RoomBookingSystem.Tests`, run as 39 test cases:

- `RoomSuitabilityTests` - capacity, equipment, case-insensitive matching, and
  the extra rule for each room type
- `BookingServiceTests` - clash detection, including the two cases most easily
  got wrong: back-to-back slots that touch but do not overlap, and the same time
  on a different date
- `AlgorithmTests` - both sort directions, sort stability, the empty list, and
  binary search hits, misses and case-insensitivity
- `RoomFactoryTests` - the type mapping, and the errors for unknown types
- `JsonDataStoreTests` - a missing file, a truncated file, an empty file, and a
  save-then-load round trip

Tests depend on `ILoggerService` rather than `FileLogger`, so they capture log
output in memory and never touch the file system. `JsonDataStoreTests` is the one
exception and it works in its own temporary folder, which it deletes afterwards.

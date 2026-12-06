CET2007 Systems Design and Development
Design Document: Scenario 3, University Room Booking System

**Module:** CET2007 Systems Design and Development
**Scenario:** 3, University Room Booking System
**Name:** _[your name]_
**Student number:** _[your student number]_


1. System purpose

A console application that helps university staff place a teaching session in a
suitable room and manage the bookings that result. Staff describe a session,
giving the module, cohort size, equipment required, date, start and end time, and the
system reports which rooms can host it and explains why the others cannot. A
booking is created only when the chosen room satisfies every rule and no
existing booking overlaps the requested slot.

The problem is not simply "is the room big enough". A computer lab with 40 seats
and 20 machines cannot host a practical for 35 students; a 220-seat lecture
theatre should not be consumed by a seminar of 12. Those rules differ by room
type, which is what drives the class design below.


2. UML class diagram

The diagram below is written in Mermaid and has been pre-rendered to
`docs/diagrams/class-diagram.png`, which is already embedded in
`Design-Document.docx` as Figure 1. The source is kept here so the diagram can be
edited and re-rendered; it also previews live in Visual Studio Code with the
Markdown Preview Mermaid extension, and on GitHub.

```mermaid
classDiagram
    direction TB

    class Room {
        <<abstract>>
        +string Id
        +string Name
        +int Capacity
        +IReadOnlyList~string~ Equipment
        +string RoomType*
        +HasEquipment(string) bool
        +CheckSuitability(TeachingSession) SuitabilityResult
        +EquipmentList() string
    }

    class StandardRoom {
        +string RoomType
    }

    class ComputerLab {
        +int Workstations
        +string RoomType
        +CheckSuitability(TeachingSession) SuitabilityResult
    }

    class LectureTheatre {
        +int MinimumCohortSize$
        +string RoomType
        +CheckSuitability(TeachingSession) SuitabilityResult
    }

    class TeachingSession {
        +string ModuleName
        +int NumberOfStudents
        +IReadOnlyList~string~ RequiredEquipment
        +DateOnly Date
        +TimeOnly StartTime
        +TimeOnly EndTime
        +OverlapsWith(TeachingSession) bool
        +TimeRange() string
    }

    class SuitabilityResult {
        +IReadOnlyList~string~ Failures
        +bool IsSuitable
        +AddFailure(string) void
        +Describe() string
    }

    class Booking {
        +string BookingId
        +string RoomId
        +TeachingSession Session
        +DateTime CreatedAt
    }

    class IRepository~T~ {
        <<interface>>
        +GetAll() IReadOnlyList~T~
        +GetById(string) T
        +Add(T) void
        +int Count
    }

    class ILoggerService {
        <<interface>>
        +Log(string) void
    }

    class ISortStrategy~T~ {
        <<interface>>
        +string Description
        +Sort(IReadOnlyList~T~) List~T~
    }

    class RoomRepository {
        -List~Room~ _rooms
        +GetById(string) Room
        +FindByName(string) List~Room~
        +Load() void
        +Save() void
    }

    class BookingService {
        -List~Booking~ _bookings
        +CreateBooking(Room, TeachingSession) Booking
        +FindConflict(string, TeachingSession) Booking
        +BookingsForRoom(string) List~Booking~
        +Load() List~string~
        +Save() void
    }

    class JsonDataStore {
        +Load~T~(string) List~T~
        +Save~T~(string, IReadOnlyList~T~) void
    }

    class FileLogger {
        <<singleton>>
        -FileLogger(string)
        +FileLogger Instance$
        +Log(string) void
    }

    class RoomFactory {
        <<static factory>>
        +Create(RoomRecord) Room$
    }

    class SortByCapacityAscending {
        +Sort(IReadOnlyList~Room~) List~Room~
    }

    class SortById {
        +Sort(IReadOnlyList~Room~) List~Room~
    }

    class ConsoleMenu {
        +Run() void
    }

    Room <|-- StandardRoom
    Room <|-- ComputerLab
    Room <|-- LectureTheatre

    IRepository <|.. RoomRepository
    ILoggerService <|.. FileLogger
    ISortStrategy <|.. SortByCapacityAscending
    ISortStrategy <|.. SortById

    Room ..> SuitabilityResult : returns
    Room ..> TeachingSession : checks against
    Booking *-- TeachingSession
    RoomRepository o-- Room
    BookingService o-- Booking
    RoomRepository ..> JsonDataStore : uses
    BookingService ..> JsonDataStore : uses
    RoomRepository ..> RoomFactory : creates rooms via
    RoomRepository ..> ILoggerService
    BookingService ..> ILoggerService
    ConsoleMenu --> RoomRepository
    ConsoleMenu --> BookingService
    ConsoleMenu --> ISortStrategy : selects at run time
```

Relationships shown

| Notation | Meaning in this system |
| -------- | ---------------------- |
| `Room <\|-- ComputerLab` | Inheritance. Three concrete room types extend the abstract `Room`. |
| `IRepository <\|.. RoomRepository` | Interface realisation. |
| `Booking *-- TeachingSession` | Composition. A booking owns its session; the session does not outlive it. |
| `RoomRepository o-- Room` | Aggregation. The repository holds rooms but does not own their lifetime. |
| `ConsoleMenu ..> ISortStrategy` | Dependency. The menu selects a strategy at run time through the interface. |


3. UML sequence diagram: creating a booking

The core process of the system: a member of staff asks for a booking, and the
request passes through input validation, the polymorphic suitability check, and
the clash check before anything is written.

```mermaid
sequenceDiagram
    actor Staff
    participant Menu as ConsoleMenu
    participant Input as ConsoleInput
    participant Repo as RoomRepository
    participant Search as SearchAlgorithms
    participant Service as BookingService
    participant Room as ComputerLab
    participant Store as JsonDataStore
    participant Log as FileLogger

    Staff->>Menu: select "Create a booking"
    Menu->>Input: ReadSession()
    Input-->>Menu: validated TeachingSession
    Menu->>Input: ReadRequiredText("Room ID")
    Input-->>Menu: "LAB02"

    Menu->>Repo: GetById("LAB02")
    Repo->>Repo: SortById (insertion sort)
    Repo->>Search: BinarySearchById(sorted, "LAB02")
    Search-->>Repo: ComputerLab
    Repo-->>Menu: ComputerLab

    Menu->>Service: CreateBooking(room, session)

    Service->>Room: CheckSuitability(session)
    note right of Room: Polymorphic: the lab runs the<br/>shared capacity and equipment<br/>rules, then its own workstation rule
    Room-->>Service: SuitabilityResult

    alt room is not suitable
        Service->>Log: Log("REJECTED ...")
        Service--xMenu: RoomUnsuitableException
        Menu-->>Staff: reason the room was rejected
    else room is suitable
        Service->>Service: FindConflict(roomId, session)
        alt an existing booking overlaps
            Service->>Log: Log("REJECTED ... clashes")
            Service--xMenu: BookingConflictException
            Menu-->>Staff: details of the clashing booking
        else slot is free
            Service->>Service: add Booking
            Service->>Log: Log("CREATED booking BK0005")
            Service-->>Menu: Booking
            Menu->>Service: Save()
            Service->>Store: Save(path, records)
            Store-->>Service: written
            Menu-->>Staff: "Booking confirmed: BK0005"
        end
    end
```


4. Design choices

4.1 Where the behaviour lives

`Program.cs` contains composition only: it builds the collaborating objects and
starts the menu. The console layer never touches a file path, and the booking
rules never touch `Console`. That separation is why `BookingService` can be unit
tested without a console test double.

```
Program.cs          composition only
Models/             Room (abstract) + three subclasses, TeachingSession, Booking
Interfaces/         IRepository<T>, ILoggerService, ISortStrategy<T>
Patterns/           RoomFactory, FileLogger, sort strategies, JSON records
Services/           JsonDataStore, RoomRepository, BookingService
Algorithms/         InsertionSort, BinarySearchById, LinearSearchByName
Exceptions/         one type per failure the system raises on purpose
UI/                 ConsoleMenu, ConsoleInput
```

4.2 Object-oriented principles

**Inheritance and polymorphism.** `Room` holds the rules every room shares:
enough capacity, and the equipment the session asked for. Each subclass overrides
`CheckSuitability`, calls `base.CheckSuitability`, and appends its own rule:

```csharp
public override SuitabilityResult CheckSuitability(TeachingSession session)
{
    var result = base.CheckSuitability(session);   // shared rules first

    if (Workstations < session.NumberOfStudents)
    {
        result.AddFailure(
            $"The lab has {Workstations} workstations but {session.NumberOfStudents} students are booked.");
    }

    return result;
}
```

`BookingService.CreateBooking` calls `room.CheckSuitability(session)` against a
`Room` reference and never asks what type the room is. Which rules run is decided
by the object, not by the caller, so adding a room type with new rules requires
no change to the booking service.

**Encapsulation.** Room and session fields are set once in the constructor and
exposed through read-only properties. Equipment lists are held privately and
exposed as `IReadOnlyList<string>`, and the constructor copies the incoming
collection, so a caller cannot alter a room's fit-out after the fact. Validation
lives in the constructors, which means an invalid `TeachingSession` or `Room`
cannot be constructed at all.

**Interfaces.** `ILoggerService` lets the service layer depend on the behaviour
of logging rather than on the file logger, which keeps the unit tests off the
file system. `IRepository<T>` and `ISortStrategy<T>` are generic, so one
abstraction serves more than one type without duplicated code.

4.3 Design patterns

| Pattern | Where | Justification |
| ------- | ----- | ------------- |
| **Factory** | `RoomFactory.Create` | JSON cannot express which subclass a record represents. The factory is the single place mapping the `roomType` string onto a class, so the rest of the system works with `Room` and never switches on type. A new room type means one case here and one subclass. |
| **Singleton** | `FileLogger.Instance` | Every component appends to one activity log. Several logger objects holding the same file open risks interleaved or lost writes. The constructor is private; the instance is built through `Lazy<T>`, which is thread-safe by default and defers touching the file until something is logged. |
| **Strategy** | `ISortStrategy<Room>`, five implementations | Each strategy supplies only a comparison rule and delegates to the shared insertion sort. `ConsoleMenu` holds a `List<ISortStrategy<Room>>` and calls `Sort` without knowing which order it selected, so a new sort order needs no change to the menu. |
| **Repository** | `RoomRepository` | Separates data access from booking logic. The service layer asks for rooms; it does not know they came from a file. |

4.4 Data structures and persistence

`List<T>` is used throughout for the room and booking collections: the data is
small, ordering matters for display, and sequential iteration is the dominant
access pattern. `IReadOnlyList<T>` is used for every collection returned to a
caller, so callers can read but not mutate internal state.

Persistence is JSON via `System.Text.Json`. The file format is deliberately kept
separate from the domain model: records are read into flat DTOs (`RoomRecord`,
`BookingRecord`) and converted afterwards. That is what makes the Factory
necessary, and it means a change to the JSON layout does not ripple through the
domain classes.

Dates and times in `BookingRecord` are held as strings and parsed explicitly with
`TryParseExact`. The file may have been edited by hand, so the application
validates them itself and can report "the start time '9am' is not in the expected
HH:mm format" instead of surfacing a deserialiser error that names no record.

The activity log is a plain text file, appended as the system runs:

```
2026-12-05 14:22:07  Application started.
2026-12-05 14:22:07  Loaded 9 rooms from Data/rooms.json.
2026-12-05 14:22:07  Loaded 4 bookings from Data/bookings.json (0 skipped).
2026-12-05 14:23:11  REJECTED booking for room LAB02 (CET2007 ... 35 students ...): The lab has 20 workstations but 35 students are booked.
2026-12-05 14:24:02  CREATED booking BK0005 for room LAB01: CET2007 ... 28 students ...
```

4.5 Algorithms

**Insertion sort**, written out by hand rather than calling `List.Sort` or
`OrderBy`. Stable, and O(n) on nearly ordered data, which suits a room list that
changes rarely; worst case O(n²), acceptable when a university has tens of rooms.
It returns a new list so the caller keeps its own ordering.

**Binary search** over rooms ordered by ID: O(log n), halving the range each step.
It is only correct on sorted input, so `RoomRepository.GetById` applies `SortById`
first. The midpoint is `low + ((high - low) / 2)` rather than `(low + high) / 2`
so it cannot overflow.

**Linear search** for partial name matches: the data is unsorted with respect to
the search term and a match can appear anywhere, so every element must be
examined. O(n).

4.6 Error handling

Every deliberate failure derives from `BookingSystemException`, so
`ConsoleMenu.Run` catches that one base type and a bad input or data problem never
ends the program. Framework exceptions are translated at the boundary:
`JsonDataStore` turns `JsonException`, `IOException` and
`UnauthorizedAccessException` into a `DataFileException` naming the file and the
problem.

Each failure is handled at the level that can decide what to do about it:

| Failure | Response | Reasoning |
| ------- | -------- | --------- |
| `rooms.json` missing or malformed | Report and close | Without rooms the system can do nothing |
| `bookings.json` missing or malformed | Warn, start with no bookings | The system is still usable |
| One malformed booking record | Warn, skip that record | One bad row should not block startup |
| Log write fails | Warn and continue | Logging is secondary to the booking |
| Save fails after a valid booking | Warn; booking stays in memory | The booking itself was valid |
| Unparseable menu input | Re-prompt | `ConsoleInput` loops until the value is usable |


4.7 Evidence of the running application

All captures below are of this application running, taken from the terminal.

![Figure 3: The room estate loaded from rooms.json, option 1 of the main menu.](screenshots/app-rooms.png)

Checking one session against every room. The explanation under each rejection
comes from the room itself, so each room type contributes its own reasons -
`LAB02` is refused on workstations, the lecture theatres on cohort size:

![Figure 4: Option 2, checking a 35-student practical needing Visual Studio against all nine rooms.](screenshots/app-suitability.png)

Creating a booking, then attempting a second booking that overlaps it:

![Figure 5: Option 3, a booking confirmed and a clashing booking refused with the conflicting booking named.](screenshots/app-booking.png)

The error handling required by the brief, covering missing and malformed data
files, an unrecognised record, individually bad records, and invalid user input:

![Figure 6: File, data and input failures, each reported with a specific message.](screenshots/app-errors.png)

The plain-text activity log written during the session above:

![Figure 7: Data/booking-log.txt after a session of sorting, booking and searching.](screenshots/app-log.png)


5. Version control

> **TO DO: this section needs your own evidence.**
>
> Create a GitHub repository, commit the solution, and paste in:
> 1. A screenshot of the repository file listing.
> 2. A screenshot of the commit history (`Insights > Commits`).
> 3. A screenshot of the rendered `README.md`.
>
> The root `README.md` of this solution is written and ready to push.

_[screenshots here]_


6. Agile board

> **TO DO: this section needs your own evidence.**
>
> Set up a Trello (or GitHub Projects) board with To Do / In Progress / Done
> columns, add the work items, and screenshot it. Suggested cards, matching how
> this system is actually built up:
>
> - Define `Room` hierarchy and suitability rules
> - `TeachingSession` validation and overlap logic
> - JSON load/save with error handling
> - `RoomFactory` for polymorphic deserialisation
> - Insertion sort + sort strategies
> - Binary and linear search
> - `BookingService` clash detection
> - Console menu and input validation
> - Activity logging
> - Unit tests
> - UML diagrams and README

_[screenshots here]_


7. Unit testing

The test project `RoomBookingSystem.Tests` uses xUnit and contains 35 test
methods across five classes. Three of these are data-driven `[Theory]` tests, so
xUnit expands them and reports **39 test cases, all passing**.

| Test class | Covers |
| ---------- | ------ |
| `RoomSuitabilityTests` | Capacity, equipment, case-insensitive equipment matching, and the extra rule for each room type; constructor validation |
| `BookingServiceTests` | Clash detection, including back-to-back slots that touch but do not overlap, and the same time on a different date; rejected bookings are not recorded |
| `AlgorithmTests` | Both sort directions, source list left unchanged, empty and already-sorted input; binary search hits, misses and case-insensitivity; linear partial-name search |
| `RoomFactoryTests` | The room-type mapping, tolerance of spacing and case, and the errors for unknown or invalid records |
| `JsonDataStoreTests` | A missing file, a truncated file, an empty file, and a save-then-load round trip |

Tests depend on `ILoggerService` and use the `InMemoryLogger` double, so they
capture log output in memory and never touch the file system. `JsonDataStoreTests`
is the one exception: it works in its own temporary folder and deletes it
afterwards.

Two tests worth highlighting, because they pin down the rules a capacity-only
implementation gets wrong:

```csharp
[Fact]
public void ComputerLab_IsNotSuitable_WhenWorkstationsAreFewerThanStudents()
{
    // The seats are sufficient but the machines are not.
    var lab = TestData.Lab(capacity: 40, workstations: 20, equipment: new[] { "Visual Studio" });
    var session = TestData.Session(students: 35, equipment: new[] { "Visual Studio" });

    var result = lab.CheckSuitability(session);

    Assert.False(result.IsSuitable);
    Assert.Contains(result.Failures, f => f.Contains("20 workstations"));
}

[Fact]
public void CreateBooking_Succeeds_WhenSlotsOnlyTouch()
{
    // A session starting exactly when the previous one ends is not a clash.
    ...
}
```

All 39 test cases pass:

![Figure 8: The full test run, showing all 39 test cases passing.](screenshots/test-run.png)

> **TO DO, optional:** the capture above is the command-line test run
> (`dotnet test`). If you would rather show Visual Studio's own Test Explorer,
> run **Test > Run All Tests** in Visual Studio 2026 and replace the image above
> with that screenshot.


8. Debugging reflection (maximum 300 words)

> **TO DO: this section must be your own account, in your own words.**
>
> The brief asks for *one genuine problem encountered during development*, and it
> has to be a problem you actually hit: the marks are for your use of the Visual
> Studio debugger, and the screenshots have to be of your session.
>
> Structure it as four short paragraphs, roughly 75 words each:
>
> 1. **The problem.** What went wrong, and what you expected instead. Be specific
>    about the symptom: a wrong value, an exception, a booking accepted that
>    should have been refused.
> 2. **How you found it.** Which debugger tools you used and what they showed.
>    Set a breakpoint, name the variable you watched in the **Watch** window and
>    the value that surprised you, and say what the **Call Stack** told you about
>    where the call came from. Screenshot the debugger *at the breakpoint*, with
>    the Watch window visible.
> 3. **The fix.** What you changed and why that addressed the cause rather than
>    the symptom.
> 4. **Verification.** How you proved it was fixed: the test you added or ran,
>    and the result.
>
> If you want a genuine problem to work on, the overlap condition in
> `TeachingSession.OverlapsWith` is the most error-prone line in the system.
> Change it to `StartTime <= other.EndTime && other.StartTime <= EndTime` and run
> the tests: `CreateBooking_Succeeds_WhenSlotsOnlyTouch` will fail, because
> back-to-back sessions (09:00–11:00 then 11:00–13:00) are then treated as
> clashing. Set a breakpoint in `FindConflict`, watch `booking.Session.EndTime`
> and `session.StartTime`, and you can see the comparison go wrong. That is a
> real debugging session you can carry out and describe honestly.

_[your reflection here, 300 words maximum]_


9. Screencast plan

Maximum 10 minutes, webcam on throughout.

| # | Section | Content | Time |
| - | ------- | ------- | ---- |
| 1 | Application demonstration | Introduce Scenario 3. Run the app, show the main menu. View rooms. Check suitability for a 35-student practical needing Visual Studio, showing `LAB02` rejected for workstations while `LAB01` passes. Create a booking. | 2 min |
| 2 | OOP implementation | `Room` abstract class; the three subclasses; `ComputerLab.CheckSuitability` calling `base` then adding its rule; `BookingService.CreateBooking` calling through a `Room` reference without knowing the type. Point out the private `_equipment` list behind `IReadOnlyList`. | 2 min |
| 3 | Data and file I/O | `List<T>` / `IRepository<T>` generics; `rooms.json` and `bookings.json`; `JsonDataStore.Load`/`Save`; open `booking-log.txt` and show the entries just written. Rename `rooms.json` and re-run to show the missing-file message; put a syntax error in it and show the malformed-JSON message. | 2 min |
| 4 | Algorithms and error handling | `InsertionSort` and `BinarySearchById` in the source, then both running from the menu. Type letters at a numeric prompt and an impossible time to show re-prompting; show a booking refused for a clash. | 1 min |
| 5 | Design patterns | `RoomFactory` (why JSON forces it), `FileLogger` (why one shared log), `ISortStrategy` (how the menu stays unchanged when an order is added). Justify each one, do not just name it. | 1 min |
| 6 | Testing and debugging | Run all tests in Test Explorer, all green. Then walk through your debugging evidence: the problem, the breakpoint, the Watch value, the fix, the passing test. | 2 min |


10. How to run

Requires Visual Studio 2026 with the .NET 10 SDK.

1. Open `RoomBookingSystem.slnx`.
2. Set `RoomBookingSystem` as the startup project.
3. Press F5.

Tests: **Test > Run All Tests**, or `dotnet test` from the solution folder.

# Flight Booking — Clean Code Challenge

A refactor of the Hymans Robertson "Clean Code Challenge" starter code. The brief lives in `Clean Code Challenge.pdf`; the original code was intentionally procedural and the goal is to refactor it toward clean, testable, OO code while adding new features.

A blow-by-blow of the refactoring decisions (and the trade-offs considered) is in [`REFACTOR_NOTES.md`](REFACTOR_NOTES.md).

## Solution layout

| Project | Type | Purpose |
| --- | --- | --- |
| `FlightBooking.Core` | class library (`net8.0`) | Domain model — passengers, flights, take-off policies, summary formatting. |
| `FlightBooking.Console` | console app (`net8.0`) | REPL that drives the domain via typed commands. |
| `FlightBooking.Core.Tests` | xUnit | Covers passenger billing, totals aggregation, take-off policies, and the summary formatter. |
| `FlightBooking.Console.Tests` | xUnit | Covers the command processor and the `use rules` command. |

Inside `FlightBooking.Core`:
- `Passengers/` — `Passenger` abstract base + one subclass per kind (`GeneralPassenger`, `LoyaltyPassenger`, `AirlineEmployeePassenger`, `DiscountedPassenger`), each implementing `Bill(FlightRoute)`.
- `Flights/` — `FlightRoute`, `Plane`, `ScheduledFlight`, `FlightTotals`, `FlightSummaryFormatter`.
- `TakeOffPolicies/` — `ITakeOffPolicy` strategy and the `Default` / `Relaxed` implementations.

Inside `FlightBooking.Console`:
- `Commands/` — `ICommand`, `CommandProcessor`, one class per verb.
- `Setup/` — `Fleet` (available aircraft) and `FlightFactory` (the seeded London → Paris flight).

## Build, run, test

```bash
# Restore + build everything
dotnet build FlightBookingProblem.sln

# Run the REPL
dotnet run --project FlightBooking.Console/FlightBooking.Console.csproj

# Run the full test suite
dotnet test

# Run a single test
dotnet test --filter "FullyQualifiedName~ScheduledFlightTests.CalculateTotals"
```

The legacy `app.config` referencing .NET Framework 4.8 is vestigial and ignored by the SDK-style build.

## REPL commands

```
add general <name> <age>
add loyalty <name> <age> <loyaltyPoints> <isUsingLoyaltyPoints>
add airline <name> <age>
add discounted <name> <age>
print summary
use rules <Default|Relaxed>
exit
```

`print summary` renders the flight report and, when the current aircraft can't take off, lists any alternative planes in the fleet that could under the active take-off policy.

## Notes on conventions

- Namespaces match assembly names (`FlightBooking.Core.*`, `FlightBooking.Console.*`). Inside the console project, `Console` resolves to the enclosing namespace rather than `System.Console`, so the three files that write to stdout use the fully-qualified `System.Console.WriteLine(...)`.
- Tests use stock xUnit `Assert.*` — no FluentAssertions/Shouldly — to keep the dependency surface small.
- `bin/` and `obj/` are gitignored. If they appear tracked, they were committed in the original starter commit; `git rm --cached` clears them without touching local files.
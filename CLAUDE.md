# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Context

This is the Hymans Robertson "Clean Code Challenge" (see `Clean Code Challenge.pdf` at the repo root for the brief). The starting code is intentionally written in a procedural, hard-to-extend style — the exercise is to refactor it toward clean, testable, OO code while adding new features (e.g. discounts, additional passenger rules, take-off criteria). Treat the existing structure as a starting point to improve, not a convention to preserve.

There is no test project in the solution yet; adding one (e.g. xUnit/NUnit) is part of the expected work.

## Commands

The solution targets **.NET 8** (`net8.0`). The legacy `app.config` referencing .NET Framework 4.8 in `FlightBookingConsole/` is vestigial and ignored by the SDK-style build.

```bash
# Restore + build the whole solution
dotnet build FlightBookingProblem.sln

# Run the console app
dotnet run --project FlightBookingConsole/FlightBooking.Console.csproj

# Once tests exist (none today)
dotnet test
dotnet test --filter "FullyQualifiedName~SomeTestClass.SomeTestMethod"
```

## Architecture

Two projects:

- **`FlightBooking.Core`** — class library holding the domain model: `ScheduledFlight`, `FlightRoute`, `Plane`, `Passenger` / `PassengerType`.
- **`FlightBookingConsole`** — `Program.cs` is a REPL that parses string commands and mutates a single static `ScheduledFlight`.

`ScheduledFlight.GetSummary()` is the heart of the domain logic and the main refactoring target. In one method it:
- iterates passengers and applies per-`PassengerType` rules (pricing, loyalty point accrual/redemption, baggage allowance),
- accumulates cost/revenue/seats taken,
- formats a multi-section text report,
- decides whether the flight may proceed (profitable, under seat cap, above `MinimumTakeOffPercentage`).

Passenger-type behaviour currently lives in a `switch` on `PassengerType` — when adding new passenger categories or rules, the typical refactor direction is polymorphism (per-type strategy / subclass) rather than extending the switch.

The console REPL in `Program.cs` uses `enteredText.Contains(...)` checks and positional `split(' ')` parsing — fragile by design. Commands:

```
add general <name> <age>
add loyalty <name> <age> <loyaltyPoints> <isUsingLoyaltyPoints>
add airline <name> <age>
print summary
exit
```

Note `Environment.Exit(1)` on `exit` returns a failure code — likely a bug worth fixing during the refactor.
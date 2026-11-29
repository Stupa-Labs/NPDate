# XML Documentation Backlog

Version `0.1.0-alpha.1` suppresses CS1591 (missing XML documentation warnings) through `<NoWarn>` in the library project. This is a deliberate alpha release concession; the suppression must be removed before `1.0.0`.

**Current gap:** 88 public members lack XML documentation as of 2026-11-29.

## Priority order

1. `NepaliDateTime` — document all public members: components (`Year`, `Month`, `Day`, `Hour`, `Minute`, `Second`, and `DayOfWeek`), `BsDayNumber`, `Ticks`, bounds, current-time properties, constructors, arithmetic methods, operators, formatting, and parsing.
2. `NepaliDateTimeExtensions` — document conversion extensions and fiscal-year helpers.
3. `NepaliDateTime.Parse` and `TryParse` overloads.
4. `NepaliFiscalYear` — document all members.
5. `NepaliNumerals` — document all public methods.
6. `NepaliCalendarNames` — document all public methods.
7. `NepaliDateTimeFormatter.TryFormat`.
8. `TithiCalculator` — document all public methods.
9. `SolarCalculator`, `LunarCalculator`, `SankrantiCalculator`, `SunriseCalculator`, and `JulianDay` — document public members, including units, conventions, and accuracy limits for astronomical APIs.

## Acceptance gate for 1.0.0

- Remove the CS1591 suppression from the project file.
- `dotnet build -c Release` produces zero warnings without the suppression.
- Enable `<WarningsAsErrors>CS1591</WarningsAsErrors>` so missing public documentation cannot regress.

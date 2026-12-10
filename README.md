# StupaLabs.Utility.NPDate

A Bikram Sambat (BS) date and time library for .NET 8.

- Converts Gregorian `DateOnly` and `DateTime` values to BS.
- Supports BS dates from 369 through 3069.
- Formats and parses English and Devanagari dates.
- Includes fiscal-year helpers and astronomical tithi calculations.

Calendar accuracy and convention limits are described in [docs/accuracy.md](docs/accuracy.md).

## Install

```bash
dotnet add package StupaLabs.Utility.NPDate
```

Target framework: `net8.0`.

## Quick start

```csharp
using StupaLabs.Utility.NPDate;

NepaliDateTime today = DateTime.Now.ToNPDate();
Console.WriteLine(today); // The default format is yyyy-MM-dd.

DateOnly adDate = today.ToAdDate();

var bs = new NepaliDateTime(2083, 8, 9); // Mangsir 9, 2083
Console.WriteLine(bs.ToString("yyyy MMMM dd dddd"));
```

## Five things to know

### 1. `Now` and `Today` have different time semantics

| Property | Date and time basis |
|---|---|
| `NepaliDateTime.Now` | Nepal civil date and Nepal Standard Time (UTC+5:45), with time preserved |
| `NepaliDateTime.Today` | Nepal civil date at midnight |
| `NepaliDateTime.UtcNow` | UTC date and time represented as BS fields |
| `NepaliDateTime.LocalNow` | Machine local date and time represented as BS fields |

Use `Now` for a current Nepal timestamp and `Today` for date-only comparisons.
`NepaliDateTime` stores calendar and wall-clock fields; it does not retain a time-zone identifier.

```csharp
Console.WriteLine(NepaliDateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
Console.WriteLine(NepaliDateTime.Today.ToString("yyyy-MM-dd HH:mm:ss"));
```

### 2. Default `ToString()` is date-only

The default format is `yyyy-MM-dd`, for compatibility with existing callers. Pass a format when you need the time.

```csharp
var now = NepaliDateTime.Now;
Console.WriteLine(now); // Date only, for example 2083-08-13
Console.WriteLine(now.ToString("HH:mm:ss"));
Console.WriteLine(now.ToString("yyyy-MM-dd HH:mm:ss"));
```

### 3. English and Devanagari formatting

```csharp
var bs = new NepaliDateTime(2083, 8, 9, 14, 35, 22);

Console.WriteLine(bs.ToString("yyyy MMMM dd dddd"));
Console.WriteLine(bs.ToString("yyyy MMMM dd ddddN"));
Console.WriteLine(bs.ToNepaliString());
```

`MMMM` and `dddd` produce full names; `MMM` and `ddd` produce abbreviated names. The `N` suffix selects Nepali script and Devanagari numerals.

### 4. Parsing

```csharp
NepaliDateTime date = NepaliDateTime.Parse("2083-08-09");
NepaliDateTime timestamp = NepaliDateTime.Parse("2083/08/09 14:35:22");
NepaliDateTime devanagari = NepaliDateTime.Parse("२०८३-०८-०९");

bool parsed = NepaliDateTime.TryParse("not a date", out _);
```

Supported inputs include ISO-style and slash/dot dates, optional time, month names, and Devanagari digits. Invalid input makes `Parse` throw `FormatException`; `TryParse` returns `false`.

### 5. Fiscal years

The Nepal fiscal year runs from Shrawan 1 through the last day of Ashadh.

```csharp
var bs = new NepaliDateTime(2083, 8, 9);
var fiscalYear = bs.GetFiscalYear();

Console.WriteLine(fiscalYear);              // FY 2083/84
Console.WriteLine(fiscalYear.Start);        // Shrawan 1, BS 2083
Console.WriteLine(fiscalYear.End);          // Last day of Ashadh, BS 2084
Console.WriteLine(fiscalYear.Contains(bs)); // True
```

## Conversion cheat sheet

| From | To | Example |
|---|---|---|
| `DateOnly` | `NepaliDateTime` | `dateOnly.ToNPDate()` |
| `DateTime` | `NepaliDateTime` | `dateTime.ToNPDate()` |
| `NepaliDateTime` | `DateOnly` | `bs.ToAdDate()` |
| `NepaliDateTime` | `DateTime` | `bs.ToDateTime()` |

The equivalent static conversions are `NepaliDateTime.FromAdDate(dateOnly)`, `NepaliDateTime.FromDateTime(dateTime)`, `bs.ToAdDate()`, and `bs.ToDateTime()`.

```csharp
DateOnly dateOnly = new(2026, 11, 25);
NepaliDateTime fromDateOnly = dateOnly.ToNPDate();

DateTime dateTime = new(2026, 11, 25, 14, 35, 22);
NepaliDateTime fromDateTime = dateTime.ToNPDate();
DateOnly backToDateOnly = fromDateTime.ToAdDate();
DateTime backToDateTime = fromDateTime.ToDateTime();
```

## Components

```csharp
var bs = new NepaliDateTime(2083, 8, 9, 14, 35, 22);

int year = bs.Year;
int month = bs.Month;
int day = bs.Day;
int hour = bs.Hour;
int minute = bs.Minute;
int second = bs.Second;
DayOfWeek weekday = bs.DayOfWeek;
int dayNumber = bs.BsDayNumber;
long ticks = bs.Ticks;
```

## Arithmetic

```csharp
var bs = new NepaliDateTime(2083, 8, 9);

NepaliDateTime nextDay = bs.AddDays(1);
NepaliDateTime nextMonth = bs.AddMonths(1);
NepaliDateTime nextYear = bs.AddYears(1);
NepaliDateTime oneHourLater = bs.AddTicks(TimeSpan.TicksPerHour);
```

Arithmetic preserves the time-of-day. Month and year operations clamp the day when the target month is shorter. Results outside the supported range throw `ArgumentOutOfRangeException`.

## Comparison

```csharp
var first = new NepaliDateTime(2083, 8, 9);
var second = new NepaliDateTime(2083, 8, 10);

bool ordered = first < second;
bool equal = first == second;
int comparison = first.CompareTo(second);
```

`NepaliDateTime` implements `IEquatable<NepaliDateTime>` and `IComparable<NepaliDateTime>`.

## Tithi

```csharp
using StupaLabs.Utility.NPDate.Astronomy;

var bs = new NepaliDateTime(2083, 8, 9);
int tithi = bs.GetTithiAtSunrise();
string name = TithiCalculator.Name(tithi);
string nepaliName = TithiCalculator.Name(tithi, nepali: true);
bool isPurnima = bs.IsPurnima;
bool isAmavasya = bs.IsAmavasya;
```

Tithi is calculated from astronomical positions at sunrise. See [docs/accuracy.md](docs/accuracy.md) for accuracy and convention notes.

## Validation status

For BS 2000–2099, month starts are compared against `NepDate` v2.0.7 and published Hamro Patro dates. The table matches 1,193 of 1,200 NepDate boundaries. Six BS 2090 month starts and the BS 2091-01-01 boundary use Hamro Patro values. A deterministic 1% sample of day conversions is checked. Ten sample years were checked day by day; BS 2090 is checked against its Hamro Patro month starts.

For BS 369–1999 and BS 2100–3069, the astronomical builder is marked `[Experimental]` pending resolution of the solar-position residual (C-5). Results in those ranges are best-effort and should not be relied on for critical scheduling.

## Known calendar irregularities

Bikram Sambat contains a small number of astronomically anomalous years published by the Nepal Panchanga Nirnayak Samiti:

- **BS 2087** — 367 days
- **BS 2090** — 365 days

These are not bugs in NPDate — they reproduce the published calendar. `GetYearLength` returns the actual value.

**Note on `NepDate` compatibility:** `NepDate` v2.0.7 reports BS 2090 as 364 days and has different starts for six months in that year. NPDate uses the Hamro Patro 365-day calendar, which is authoritative for this release.

The modern date table is designed to reproduce its documented oracle and published-calendar anchors; this does not imply that every date is independently validated against an official almanac. See [docs/accuracy.md](docs/accuracy.md) and [agent-docs/oracle-verification.md](agent-docs/oracle-verification.md).

## Build and test

```powershell
dotnet build NPDate.slnx -c Release
dotnet test NPDate.slnx -c Release
```

## License

MIT. See [LICENSE.txt](LICENSE.txt).

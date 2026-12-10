# NPDate Accuracy Statement

## Solar and lunar position accuracy

- **Sun geometric longitude:** approximately 0.01° with the truncated Meeus Chapter 25 implementation.
- **Moon geometric longitude:** approximate accuracy depends on the truncated Meeus Chapter 47 series.
- **Sankranti moment:** approximately 15 minutes from the solar longitude accuracy.
- **Tithi number:** correct for the vast majority of days; a one-tithi difference is possible when elongation is close to a 12° boundary.

These are algorithm-level estimates, not independent validation of every calendar date.

## BS 2000–2099 precalculated table

`PrecalculatedMonthStarts` holds month boundaries for BS 2000–2099. The boundaries are generated from `NepDate` v2.0.7 `EnglishDate` values by `tools/GeneratePrecalcTable`, with all BS 2090 month starts overridden to the Hamro Patro calendar and the BS 2091 Baishakh 1 rollover set to 2034-04-15. The main `BsLookupTable` day-to-date table is regenerated from those boundaries. The table matches 1,193/1,200 NepDate month starts; this package comparison is not proof against every official calendar.

| BS year | Baishakh 1 (AD) | Verified against |
|---:|---|---|
| 2000 | 1943-04-14 | [Hamro Patro](https://www.hamropatro.com/en/calendar/2000/1), 2026-11-29 |
| 2025 | 1968-04-13 | [Hamro Patro](https://www.hamropatro.com/en/calendar/2025/1), 2026-11-29 |
| 2050 | 1993-04-13 | [Hamro Patro](https://www.hamropatro.com/en/calendar/2050/1), 2026-11-29 |
| 2075 | 2018-04-14 | [Hamro Patro](https://www.hamropatro.com/en/calendar/2075/1), 2026-11-29 |
| 2082 | 2025-04-14 | [Hamro Patro](https://www.hamropatro.com/en/calendar/2082/1), 2026-11-29 |
| 2083 | 2026-04-14 | [Hamro Patro](https://www.hamropatro.com/en/calendar/2083/1), 2026-11-29 |
| 2099 | 2042-04-14 | [Hamro Patro](https://www.hamropatro.com/en/calendar/2099/1), 2026-11-29 |

“Verified” here means only that these Baishakh 1 anchors match the cited Hamro Patro pages. It does not guarantee every month start in those years matches. The C# source arrays are emitted by `tools/StupaLabs.Utility.NPDate.CodeGen`; their modern-range values are seeded by `tools/GeneratePrecalcTable`. NepDate comparison covers every month start in the range, while independent almanac checks remain limited to the cited anchors and month starts.

Additional cited Hamro Patro checks cover BS 2050 months 2 and 12; BS 2083 month 8; Baishakh 1 of BS 2087, 2088, 2090, and 2091; and all twelve month starts of BS 2090. Six BS 2090 month starts differ from NepDate. The seventh NepDate difference is the BS 2091 Baishakh 1 rollover. Sampled-year and deterministic day-level results are recorded in [`agent-docs/oracle-verification.md`](../agent-docs/oracle-verification.md); NepDate is an implementation oracle, not an official almanac.

Hamro Patro month starts place BS 2087 at 367 days and BS 2090 at 365 days. NepDate v2.0.7 reports BS 2090 as 364 days and differs from Hamro Patro at six month starts during that year; NPDate uses Hamro Patro's twelve published starts for BS 2090. Its 2091 Baishakh start is also sourced from Hamro Patro. At BS 2091 Jestha 1, Hamro Patro projects 2034-05-16 while NPDate and seven independent sources project 2034-05-15. Hamro Patro's 2091 Aashadh page lists 2034-06-16, versus NPDate's 2034-06-15, and its Baishakh 2092 page lists 2035-04-16, versus NPDate's 2035-04-14. BS 2091 and 2092 are future years without official NPNS calendars, so these remain source projection differences. Other oracle-generated year boundaries are retained, including unusual lengths where reported by the oracle.

## Other BS years

Outside BS 2000–2099 the date table comes from the astronomical builder and remains experimental pending C-5 validation.

BS 369–1999 and BS 2100–3069 use astronomical computation. Month starts may differ by one civil day from a local published calendar when conventions differ.

## Known discrepancy: ayanamsa convention

The library's `LahiriAyanamsa` polynomial follows the Lahiri convention and reproduces Swiss Ephemeris Lahiri values to the precision checked in project diagnostics. Nepali almanacs may use a Surya-Siddhanta-derived convention with a different zero epoch; the reported offset is approximately 0.2–0.3°, which can move a Sankranti instant by as much as six hours. The modern table determines civil-day placement for BS 2000–2099; it does not make a Lahiri instant identical to an instant calculated under another convention.

Do not tune the Lahiri polynomial to match a single almanac instant. Comparisons against another convention should be documented as known discrepancies and should not assert tighter precision than the algorithm and conventions support.

### Brischik Sankranti 2083 spot check

The checked civil month start is 2026-11-17 (BS 2083-08-01); Hamro Patro's calendar page is the source for that civil date: [BS 2083, month 8](https://www.hamropatro.com/en/calendar/2083/8). The project supplied an exact Nepal almanac moment of 2026-11-17 01:26 NPT (2026-11-16 19:41 UTC, JD 2461361.320139). That exact instant's original almanac/source has not been independently identified.

The current Lahiri sidereal solver returns JD 2461361.084742 (2026-11-16 19:47:01 UTC) for 210° and Lahiri ayanamsa 24.228519°. Relative to the supplied instant, this is -339.0 minutes. The civil-day placement remains correct because the checked-in modern month-start table places BS 2083-08-01 on November 17. This time-of-day comparison is recorded as a convention/reference discrepancy; the source convention is unconfirmed, and no correction has been applied to the astronomy solver.

For context, the 2026 apparent solar crossing diagnostic residuals versus the listed timeanddate event times are March -8.09 min, June -4.44 min, September +3.74 min, and December -0.48 min. The acceptance tolerance is +/-15 minutes, consistent with the approximate 0.01 degree accuracy of this truncated solar algorithm. These event checks do not establish that two sidereal almanac conventions are equivalent.

## Time zones

`NepaliDateTime` stores a Bikram Sambat date and wall-clock time with no time-zone identifier. Its current-time properties use these explicit bases:

| Property | Date basis | Time basis |
|---|---|---|
| `NepaliDateTime.Now` | Nepal civil date | Nepal Standard Time (UTC+5:45) |
| `NepaliDateTime.Today` | Nepal civil date | Midnight (zero) |
| `NepaliDateTime.UtcNow` | UTC civil date | UTC |
| `NepaliDateTime.LocalNow` | Machine local date | Machine local time |

Use `Now` when asking for the current BS date and time in Nepal. Use `LocalNow` or `UtcNow` when the corresponding machine-local or UTC wall-clock value is intended. The difference between `Now` and a local clock is the expected difference between Nepal time and that local time zone.

`ToDateTime()` returns a `DateTime` with `Kind = Unspecified` and the same stored date and time fields; it does not convert between time zones. To assign a zone, compose a `DateTimeOffset` explicitly, for example `new DateTimeOffset(value.ToDateTime(), TimeSpan.FromHours(5.75))` for a Nepal wall-clock value.

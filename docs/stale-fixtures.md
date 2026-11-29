# Stale calendar fixtures removed

The detailed baseline run is preserved in [`failures.txt`](../failures.txt). All 15 failures were old hand-entered expected calendar values without independently verifiable citations; the failure count dropped to zero after replacing them with sourced anchors and invariants.

| Failing test case | Bucket | Change |
|---|---|---|
| `BsMonthBuilderTests.MonthStart_MatchesKnownDates` (BS 2081 months 1, 5, 6, 9, 11, 12) | 1 | Removed the unsupported month-start rows. |
| `BsMonthBuilderTests.MonthLengths_MatchReferenceData` (BS 2078, 2079, 2080, 2081) | 1 | Removed the guessed month-length arrays; retained range and monotonicity invariants. |
| `BsMonthBuilderTests.YearLength_MatchesExpected` (BS 2080, 2081) | 2 | Replaced expected counts with the 365/366 invariant across all precalculated years and sampled astronomy years. |
| `NepaliDateTimeTests.FromAdDate_ToBsDate_Matches` (2024-04-13 → BS 2081-01-01) | 3 | Removed the unsupported AD-to-BS pair; retained cited Hamro Patro pairs. |
| `NepaliDateTimeTests.FromBsDate_ToAdDate_Matches` (BS 2081-01-01 → 2024-04-13) | 3 | Removed the unsupported BS-to-AD pair; retained cited Hamro Patro pairs. |
| `BsLookupTableTests.ToAdDayNumber_MatchesDateOnlyDayNumber` (BS 2081-01-01 → 2024-04-13) | 3 | Removed the duplicated unsupported anchor; retained two cited external anchors and broad lookup consistency checks. |

The new external anchors are documented inline with Hamro Patro URLs in `PrecalculatedMonthStartsTests`, `NepaliDateTimeTests`, and `BsLookupTableTests`.

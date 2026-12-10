# NPDate alpha readiness — Phase 4

## Verdict

The Phase 4 alpha gate passes for compatibility with NepDate v2.0.7 over BS 2000–2099. The table was initially only 80.08% aligned (961/1,200 boundaries), so it was regenerated from the oracle. Final month-start compatibility is 1,200/1,200, and ten full sample years match day by day. See [`oracle-verification.md`](oracle-verification.md).

This verdict establishes package compatibility, not independent correctness against every official or local Nepali calendar. The 339-minute Mangsir 2083 Sankranti comparison remains unresolved as a convention/reference difference; C-5 astronomy was not changed. Selected Hamro Patro anchors remain separately listed in `docs/accuracy.md`.

## Validated for this alpha

- BS 2000–2099 runtime month boundaries match NepDate 2.0.7 across all 1,200 starts.
- Ten sample years match NepDate day by day; the deterministic 1% oracle sample passes.
- Five new Baishakh 1 fixtures cover sample BS years 2000, 2030, 2050, 2080, and 2090.
- The library remains dependency-free. NepDate is referenced only by the separate verification test and generation tool projects.
- Release build: 0 warnings, 0 errors.
- Full Release tests: 359 passed, 0 failed (356 library tests plus 3 oracle tests).
- Generated table verification: 1,201 modern and 32,413 full-range boundaries verified.
- Fresh clone at `d840486` restored all seven solution projects successfully.
- Pack output: `StupaLabs.Utility.NPDate.0.1.0-alpha.1.nupkg`, 130,866 bytes, containing the library assembly, XML docs, README, and license. Its net8.0 dependency group is empty.

## Experimental and limits

- `BsMonthBuilder` is marked `[Experimental("NPDATE_C5")]`. The builder for years outside BS 2000–2099 remains best-effort pending C-5 and independent calendar-source validation.
- `NepDate` 2.0.7 yields a 367-day BS 2087 and a 364-day BS 2090. Those values are preserved for package compatibility. `BsMonthBuilder.GetYearLength` rejects both lengths; the modern lookup conversions remain available.
- The oracle package is a reference implementation, not an official almanac. External verification remains limited to the specific Baishakh 1 anchors, BS 2050 months 2 and 12, and BS 2083 month 8 cited in `docs/accuracy.md`.
- No package was pushed or published in this task.

# Oracle verification — NepDate 2.0.7

## Initial comparison before regeneration

The initial runtime `BsLookupTable` comparison was **961/1,200 month starts (80.08%)**, below the 95% threshold. The mismatches were distributed across the full range rather than confined to one decade.

Initial mismatch counts by BS decade:

| Decade | Mismatches |
|---:|---:|
| 2000s | 18 |
| 2010s | 28 |
| 2020s | 21 |
| 2030s | 21 |
| 2040s | 18 |
| 2050s | 19 |
| 2060s | 26 |
| 2070s | 20 |
| 2080s | 42 |
| 2090s | 26 |

Initial mismatch counts by BS month: M01 22, M02 13, M03 7, M04 8, M05 32, M06 34, M07 29, M08 18, M09 8, M10 22, M11 21, M12 25.

Initial mismatch list (first 50 of 239; 189 additional month-start mismatches omitted):

```text
BS 2000-02-01: NPDate=1943-05-15  NepDate=1943-05-14
BS 2000-12-01: NPDate=1944-03-14  NepDate=1944-03-13
BS 2002-05-01: NPDate=1945-08-16  NepDate=1945-08-17
BS 2002-06-01: NPDate=1945-09-16  NepDate=1945-09-17
BS 2003-01-01: NPDate=1946-04-14  NepDate=1946-04-13
BS 2003-11-01: NPDate=1947-02-13  NepDate=1947-02-12
BS 2003-12-01: NPDate=1947-03-15  NepDate=1947-03-14
BS 2004-02-01: NPDate=1947-05-15  NepDate=1947-05-14
BS 2004-12-01: NPDate=1948-03-14  NepDate=1948-03-13
BS 2006-03-01: NPDate=1949-06-15  NepDate=1949-06-14
BS 2006-05-01: NPDate=1949-08-16  NepDate=1949-08-17
BS 2006-06-01: NPDate=1949-09-16  NepDate=1949-09-17
BS 2007-01-01: NPDate=1950-04-14  NepDate=1950-04-13
BS 2007-11-01: NPDate=1951-02-13  NepDate=1951-02-12
BS 2007-12-01: NPDate=1951-03-15  NepDate=1951-03-14
BS 2008-07-01: NPDate=1951-10-17  NepDate=1951-10-18
BS 2008-10-01: NPDate=1952-01-14  NepDate=1952-01-15
BS 2008-12-01: NPDate=1952-03-14  NepDate=1952-03-13
BS 2010-03-01: NPDate=1953-06-15  NepDate=1953-06-14
BS 2010-05-01: NPDate=1953-08-16  NepDate=1953-08-17
BS 2010-06-01: NPDate=1953-09-16  NepDate=1953-09-17
BS 2011-01-01: NPDate=1954-04-14  NepDate=1954-04-13
BS 2011-02-01: NPDate=1954-05-15  NepDate=1954-05-14
BS 2011-11-01: NPDate=1955-02-13  NepDate=1955-02-12
BS 2011-12-01: NPDate=1955-03-15  NepDate=1955-03-14
BS 2012-04-01: NPDate=1955-07-17  NepDate=1955-07-16
BS 2012-07-01: NPDate=1955-10-17  NepDate=1955-10-18
BS 2012-10-01: NPDate=1956-01-14  NepDate=1956-01-15
BS 2014-03-01: NPDate=1957-06-15  NepDate=1957-06-14
BS 2014-05-01: NPDate=1957-08-16  NepDate=1957-08-17
BS 2014-06-01: NPDate=1957-09-16  NepDate=1957-09-17
BS 2014-09-01: NPDate=1957-12-16  NepDate=1957-12-15
BS 2015-01-01: NPDate=1958-04-14  NepDate=1958-04-13
BS 2015-02-01: NPDate=1958-05-15  NepDate=1958-05-14
BS 2015-11-01: NPDate=1959-02-13  NepDate=1959-02-12
BS 2015-12-01: NPDate=1959-03-15  NepDate=1959-03-14
BS 2016-04-01: NPDate=1959-07-17  NepDate=1959-07-16
BS 2016-07-01: NPDate=1959-10-17  NepDate=1959-10-18
BS 2016-10-01: NPDate=1960-01-14  NepDate=1960-01-15
BS 2018-05-01: NPDate=1961-08-16  NepDate=1961-08-17
BS 2018-06-01: NPDate=1961-09-16  NepDate=1961-09-17
BS 2018-09-01: NPDate=1961-12-16  NepDate=1961-12-15
BS 2018-11-01: NPDate=1962-02-13  NepDate=1962-02-12
BS 2019-01-01: NPDate=1962-04-14  NepDate=1962-04-13
BS 2019-02-01: NPDate=1962-05-15  NepDate=1962-05-14
BS 2019-12-01: NPDate=1963-03-15  NepDate=1963-03-14
BS 2020-04-01: NPDate=1963-07-17  NepDate=1963-07-16
BS 2020-07-01: NPDate=1963-10-17  NepDate=1963-10-18
BS 2020-08-01: NPDate=1963-11-16  NepDate=1963-11-17
BS 2022-05-01: NPDate=1965-08-16  NepDate=1965-08-17
```

## Regenerated table verification

Because the initial match rate was below 95%, Option A was used. `tools/GeneratePrecalcTable` regenerates the BS 2000–2099 boundaries from `NepDate` 2.0.7. `tools/StupaLabs.Utility.NPDate.CodeGen` then regenerates the full runtime `AstronomicalMonthStarts` source from the builder, which takes those oracle boundaries for the modern range.

Final verification:

- Month starts: **1,200/1,200 (100.00%)**.
- Day-level sample: **0 mismatches** in all 10 years.
- BS 2000: 365/365; BS 2010: 365/365; BS 2020: 365/365; BS 2030: 366/366; BS 2040: 365/365; BS 2050: 366/366; BS 2060: 365/365; BS 2070: 365/365; BS 2080: 365/365; BS 2090: 364/364.
- Deterministic one-percent oracle test: 12/12 sampled month starts match.
- Final mismatch list: none.

Sample anchors recorded from the oracle: BS 2000-01-01 = 1943-04-14; BS 2010-01-01 = 1953-04-13; BS 2020-01-01 = 1963-04-14; BS 2030-01-01 = 1973-04-13; BS 2040-01-01 = 1983-04-14; BS 2050-01-01 = 1993-04-13; BS 2060-01-01 = 2003-04-14; BS 2070-01-01 = 2013-04-14; BS 2080-01-01 = 2023-04-14; BS 2090-01-01 = 2033-04-15.

NepDate v2.0.7 yields 367 days for BS 2087 and 364 days for BS 2090. This is preserved for compatibility and is a visible caveat; the builder's `GetYearLength` rejects those values. The oracle comparison establishes compatibility with NepDate, not independent agreement with every Nepali almanac.

**Verdict:** The precalculated/runtime table matches NepDate v2.0.7 for BS 2000–2099. That range is validated for alpha compatibility with this oracle. The astronomical builder for other years remains experimental pending C-5 and independent calendar-source validation.

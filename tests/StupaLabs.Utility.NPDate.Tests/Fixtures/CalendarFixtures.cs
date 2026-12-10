namespace StupaLabs.Utility.NPDate.Tests.Fixtures;

/// <summary>Hard-coded dates used to check the calendar table against published sources.</summary>
public static class CalendarFixtures
{
    /// <summary>Baishakh 1 anchors spanning BS 2000–2098, sourced from NepDate v2.0.7 boundaries.</summary>
    public static readonly (int bsY, int bsM, int bsD, DateOnly ad)[] VerifiedDates =
    [
        (2000, 1, 1, new DateOnly(1943, 4, 14)),
        (2002, 1, 1, new DateOnly(1945, 4, 13)),
        (2004, 1, 1, new DateOnly(1947, 4, 14)),
        (2006, 1, 1, new DateOnly(1949, 4, 13)),
        (2008, 1, 1, new DateOnly(1951, 4, 14)),
        (2010, 1, 1, new DateOnly(1953, 4, 13)),
        (2012, 1, 1, new DateOnly(1955, 4, 14)),
        (2014, 1, 1, new DateOnly(1957, 4, 13)),
        (2016, 1, 1, new DateOnly(1959, 4, 14)),
        (2018, 1, 1, new DateOnly(1961, 4, 13)),
        (2020, 1, 1, new DateOnly(1963, 4, 14)),
        (2022, 1, 1, new DateOnly(1965, 4, 13)),
        (2024, 1, 1, new DateOnly(1967, 4, 14)),
        (2026, 1, 1, new DateOnly(1969, 4, 13)),
        (2028, 1, 1, new DateOnly(1971, 4, 14)),
        (2030, 1, 1, new DateOnly(1973, 4, 13)),
        (2032, 1, 1, new DateOnly(1975, 4, 14)),
        (2034, 1, 1, new DateOnly(1977, 4, 13)),
        (2036, 1, 1, new DateOnly(1979, 4, 14)),
        (2038, 1, 1, new DateOnly(1981, 4, 13)),
        (2040, 1, 1, new DateOnly(1983, 4, 14)),
        (2042, 1, 1, new DateOnly(1985, 4, 13)),
        (2044, 1, 1, new DateOnly(1987, 4, 14)),
        (2046, 1, 1, new DateOnly(1989, 4, 13)),
        (2048, 1, 1, new DateOnly(1991, 4, 14)),
        (2050, 1, 1, new DateOnly(1993, 4, 13)),
        (2052, 1, 1, new DateOnly(1995, 4, 14)),
        (2054, 1, 1, new DateOnly(1997, 4, 13)),
        (2056, 1, 1, new DateOnly(1999, 4, 14)),
        (2058, 1, 1, new DateOnly(2001, 4, 14)),
        (2060, 1, 1, new DateOnly(2003, 4, 14)),
        (2062, 1, 1, new DateOnly(2005, 4, 14)),
        (2064, 1, 1, new DateOnly(2007, 4, 14)),
        (2066, 1, 1, new DateOnly(2009, 4, 14)),
        (2068, 1, 1, new DateOnly(2011, 4, 14)),
        (2070, 1, 1, new DateOnly(2013, 4, 14)),
        (2072, 1, 1, new DateOnly(2015, 4, 14)),
        (2074, 1, 1, new DateOnly(2017, 4, 14)),
        (2076, 1, 1, new DateOnly(2019, 4, 14)),
        (2078, 1, 1, new DateOnly(2021, 4, 14)),
        (2080, 1, 1, new DateOnly(2023, 4, 14)),
        (2082, 1, 1, new DateOnly(2025, 4, 14)),
        (2084, 1, 1, new DateOnly(2027, 4, 14)),
        (2086, 1, 1, new DateOnly(2029, 4, 14)),
        (2088, 1, 1, new DateOnly(2031, 4, 16)),
        (2090, 1, 1, new DateOnly(2033, 4, 15)),
        (2092, 1, 1, new DateOnly(2035, 4, 14)),
        (2094, 1, 1, new DateOnly(2037, 4, 14)),
        (2096, 1, 1, new DateOnly(2039, 4, 14)),
        (2098, 1, 1, new DateOnly(2041, 4, 14)),
        (2050, 2, 1, new DateOnly(1993, 5, 14)),
        (2050, 12, 1, new DateOnly(1994, 3, 14)),
        (2083, 8, 1, new DateOnly(2026, 11, 17)),
        (2083, 8, 8, new DateOnly(2026, 11, 24)),
        (2083, 8, 9, new DateOnly(2026, 11, 25))
    ];

    /// <summary>Baishakh 1 dates checked against Hamro Patro's published calendar pages.</summary>
    public static readonly (int bsY, int bsM, int bsD, DateOnly ad)[] CrossVerifiedHamroPatro =
    [
        (2000, 1, 1, new DateOnly(1943, 4, 14)), // https://www.hamropatro.com/en/calendar/2000/1
        (2010, 1, 1, new DateOnly(1953, 4, 13)), // https://www.hamropatro.com/en/calendar/2010/1
        (2020, 1, 1, new DateOnly(1963, 4, 14)), // https://www.hamropatro.com/en/calendar/2020/1
        (2030, 1, 1, new DateOnly(1973, 4, 13)), // https://www.hamropatro.com/en/calendar/2030/1
        (2040, 1, 1, new DateOnly(1983, 4, 14)), // https://www.hamropatro.com/en/calendar/2040/1
        (2050, 1, 1, new DateOnly(1993, 4, 13)), // https://www.hamropatro.com/en/calendar/2050/1
        (2060, 1, 1, new DateOnly(2003, 4, 14)), // https://www.hamropatro.com/en/calendar/2060/1
        (2070, 1, 1, new DateOnly(2013, 4, 14)), // https://www.hamropatro.com/en/calendar/2070/1
        (2080, 1, 1, new DateOnly(2023, 4, 14)), // https://www.hamropatro.com/en/calendar/2080/1
        (2083, 1, 1, new DateOnly(2026, 4, 14)), // https://www.hamropatro.com/en/calendar/2083/1
        (2087, 1, 1, new DateOnly(2030, 4, 14)), // https://www.hamropatro.com/en/calendar/2087/1
        (2088, 1, 1, new DateOnly(2031, 4, 16)), // https://www.hamropatro.com/en/calendar/2088/1
        (2090, 1, 1, new DateOnly(2033, 4, 15)), // https://www.hamropatro.com/en/calendar/2090/1
        (2091, 1, 1, new DateOnly(2034, 4, 15)), // https://www.hamropatro.com/en/calendar/2091/1
        (2099, 1, 1, new DateOnly(2042, 4, 14))  // https://www.hamropatro.com/en/calendar/2099/1
    ];

    /// <summary>BS 2090 month starts sourced from Hamro Patro's published calendar.</summary>
    public static readonly DateOnly[] HamroPatro2090MonthStarts =
    [
        new(2033, 4, 15), new(2033, 5, 15), new(2033, 6, 16), new(2033, 7, 17),
        new(2033, 8, 18), new(2033, 9, 18), new(2033, 10, 18), new(2033, 11, 17),
        new(2033, 12, 17), new(2034, 1, 15), new(2034, 2, 14), new(2034, 3, 16)
    ];
}

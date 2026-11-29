// benchmarks/NPDate.Throughput/AccuracyValidator.cs
using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;

public static class AccuracyValidator
{
    public static void Run()
    {
        Console.WriteLine("═══ Accuracy validation: BS 2083 → 2099 ═══");
        int failures = 0;
        int daysChecked = 0;
        int yearsChecked = 0;

        var bsCursor = new NepaliDateTime(2083, 1, 1);
        int lastDayOfBs2099 = BsLookupTable.GetMonthLength(2099, 12);
        var bsEnd = new NepaliDateTime(2099, 12,lastDayOfBs2099);

        while (bsCursor <= bsEnd)
        {
            // Property 1: AD↔BS round-trip must be bijective
            var ad = bsCursor.ToAdDate();
            var back = NepaliDateTime.FromAdDate(ad);
            if (back.Year != bsCursor.Year || back.Month != bsCursor.Month
                || back.Day != bsCursor.Day)
            {
                Console.WriteLine($"  ✗ Round-trip mismatch: {bsCursor} → {ad:yyyy-MM-dd} → {back}");
                failures++;
            }

            // Property 2: consecutive days differ by exactly 1
            var next = bsCursor.AddDays(1);
            if (next.ToAdDate() != ad.AddDays(1))
            {
                Console.WriteLine($"  ✗ Day continuity broken at {bsCursor}");
                failures++;
            }

            // Property 3: month boundaries are consistent
            // (only test at month day 1)
            if (bsCursor.Day == 1)
            {
                int monthLen = BsLookupTable.GetMonthLength(bsCursor.Year, bsCursor.Month);
                if (monthLen < 29 || monthLen > 32)
                {
                    Console.WriteLine($"  ✗ BS {bsCursor.Year}-{bsCursor.Month:D2}: implausible month length {monthLen}");
                    failures++;
                }
            }

            daysChecked++;
            bsCursor = next;
        }

        // Property 4: year lengths are 365 or 366
        for (int y = 2083; y <= 2084; y++)
        {
            int len = BsMonthBuilder.GetYearLength(y);
            if (len != 365 && len != 366)
            {
                Console.WriteLine($"  ✗ BS {y}: year length {len} (expected 365 or 366)");
                failures++;
            }
            yearsChecked++;
        }

        Console.WriteLine($"  Days checked:  {daysChecked:N0}");
        Console.WriteLine($"  Years checked: {yearsChecked}");
        Console.WriteLine($"  Failures:      {failures}");
    }
}
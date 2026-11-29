using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Astronomy;
using StupaLabs.Utility.NPDate.Calendar;
using System.Diagnostics;

// ─────────────────────────────────────────────────────────────
//  Pre-build a ~6200-day working set spanning BS 2083 → 2099
//  (17 years, entirely in L2/L3 cache)
// ─────────────────────────────────────────────────────────────
bool throughput = false;
Console.OutputEncoding = System.Text.Encoding.UTF8;

if (throughput)
{

    var bsStart = new NepaliDateTime(2083, 1, 1);
    var adStart = bsStart.ToAdDate();

    const int Days = 6200;
    var adDates = new DateOnly[Days];
    var bsDates = new NepaliDateTime[Days];
    for (int i = 0; i < Days; i++)
    {
        adDates[i] = adStart.AddDays(i);
        bsDates[i] = NepaliDateTime.FromAdDate(adDates[i]);
    }

    Console.WriteLine($"Working set: {Days} days from {adStart:yyyy-MM-dd} (BS 2083-01-01)");
    Console.WriteLine($"BS range: {bsDates[0].ToString()} → {bsDates[Days - 1].ToString()}");
    Console.WriteLine();

    // ─────────────────────────────────────────────────────────────
    //  Warmup — forces Tier-1 JIT compilation of all methods
    // ─────────────────────────────────────────────────────────────
    long warm = 0;
    for (int i = 0; i < 200_000; i++)
    {
        int k = i % Days;
        var bs = NepaliDateTime.FromAdDate(adDates[k]);
        warm += bs.Year + bs.Month + bs.Day + (long)bs.BsDayNumber;
        warm += bsDates[k].ToAdDate().DayNumber;
    }
    Console.WriteLine($"Warmup sum: {warm & 0xFF} (proves results were used)");
    Console.WriteLine();



    var counts = new[] { 1_000_000, 10_000_000, 100_000_000, 1_000_000_000 };

    // ─────────────────────────────────────────────────────────────
    //  AD → BS  (FromAdDate + component extraction)
    // ─────────────────────────────────────────────────────────────
    Console.WriteLine("═══ AD → BS (FromAdDate + Year/Month/Day) ═══");
    Console.WriteLine($"{"N",12} | {"Wall time",10} | {"ns/op",8} | {"GB/s*",6} | checksum");
    foreach (int n in counts)
    {
        GC.Collect(); GC.WaitForPendingFinalizers();
        long sum = 0;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            var bs = NepaliDateTime.FromAdDate(adDates[i % Days]);
            sum += bs.Year + bs.Month + bs.Day + (long)bs.BsDayNumber;
        }
        sw.Stop();

        double ns = sw.Elapsed.TotalNanoseconds / n;
        double gbs = n * 12.0 / sw.Elapsed.TotalSeconds / 1e9;  // 12 B per op (bs struct)
        Console.WriteLine($"{n,12:N0} | {sw.Elapsed.TotalSeconds,8:F3} s | {ns,7:F3} | {gbs,6:F1} | {sum & 0xFF}");
    }
    Console.WriteLine();

    // ─────────────────────────────────────────────────────────────
    //  BS → AD
    // ─────────────────────────────────────────────────────────────
    Console.WriteLine("═══ BS → AD (ToAdDate) ═══");
    foreach (int n in counts)
    {
        GC.Collect(); GC.WaitForPendingFinalizers();
        long sum = 0;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            sum += bsDates[i % Days].ToAdDate().DayNumber;
        }
        sw.Stop();

        double ns = sw.Elapsed.TotalNanoseconds / n;
        Console.WriteLine($"{n,12:N0} | {sw.Elapsed.TotalSeconds,8:F3} s | {ns,7:F3} |       | {sum & 0xFF}");
    }
    Console.WriteLine();

    // ─────────────────────────────────────────────────────────────
    //  Full "render a date-picker cell" pattern
    //  (Year + Month + Day + DayOfWeek + formatted day)
    // ─────────────────────────────────────────────────────────────
    Console.WriteLine("═══ Full cell render (Year+Month+Day+DayOfWeek) ═══");
    foreach (int n in counts)
    {
        GC.Collect(); GC.WaitForPendingFinalizers();
        long sum = 0;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            var bs = bsDates[i % Days];
            sum += bs.Year + bs.Month + bs.Day + (int)bs.DayOfWeek + bs.BsDayNumber;
        }
        sw.Stop();

        double ns = sw.Elapsed.TotalNanoseconds / n;
        Console.WriteLine($"{n,12:N0} | {sw.Elapsed.TotalSeconds,8:F3} s | {ns,7:F3} |       | {sum & 0xFF}");
    }
    Console.WriteLine();

    // ─────────────────────────────────────────────────────────────
    //  Memory allocation check (should be 0 on all above)
    // ─────────────────────────────────────────────────────────────
    long allocBefore = GC.GetTotalAllocatedBytes(precise: true);
    for (int i = 0; i < 1_000_000; i++)
    {
        var bs = NepaliDateTime.FromAdDate(adDates[i % Days]);
        _ = bs.Year + bs.Month + bs.Day;
    }
    long allocAfter = GC.GetTotalAllocatedBytes(precise: true);
    Console.WriteLine($"Allocations across 1M conversions: {allocAfter - allocBefore} B (expected: 0)");


    AccuracyValidator.Run();

}

// actual date conversion today 
Console.WriteLine("---------------");
Console.WriteLine("Actual today conversion ");
Console.WriteLine("---------------");

var today = NepaliDateTime.Today;

var bss = new NepaliDateTime(2083, 8, 9);   // 2083 Mangsir 9

DateOnly adDate = bss.ToAdDate();           // 2026-11-25
DateTime adDt   = bss.ToDateTime();         // 2026-11-25 00:00:00
Console.WriteLine(adDate);    // 11/25/2026
// Path A — goes through ComputeMonthStarts, applies AstronomyCorrections
var pathA = BsMonthBuilder.GetMonthStart(2083, 8).AddDays(9 - 1);   // Mangsir 1 + 8
Console.WriteLine(pathA);              // → 2026-11-25  (correct)

// Path B — goes through packed table + _tableStartAdDayNumber
var pathB = new NepaliDateTime(2083, 8, 9).ToAdDate();
Console.WriteLine(pathB);              // → 2026-11-24  ← your bug


Console.WriteLine(today.ToString("yyyy MMMM dd dddd"));  // 2082 Baishakh 01 Monday
Console.WriteLine(today.ToString("yyyy MMMM dd HH:mm:ss tt"));
Console.WriteLine(today.IsPurnima);
Console.WriteLine(today.ToString("yyyy MMMM dd  tt"));
Console.WriteLine(today.ToNepaliString());


Console.WriteLine(today.GetMonthName());
Console.WriteLine(today.BsDayNumber);
Console.WriteLine(today.DayOfWeek);
Console.WriteLine(today.GetDayName());
Console.WriteLine(today.ToAdDate());

Console.WriteLine("---------------");
Console.WriteLine("Time debug");
Console.WriteLine("---------------");

Console.WriteLine(today.TimeOfDay);
Console.WriteLine(NepaliDateTime.NowInNepal);
Console.WriteLine(NepaliDateTime.NowSystemLocal);

Console.WriteLine("---------------");





// Mangsir 2083 = signIndex 7 (Vrishchika / Scorpio)
var jd = SankrantiCalculator.FindSankranti(7, 2083);
var nepalTime = NepalTime.ToNepalDateTime(jd);
var sidereal = SankrantiCalculator.SiderealLongitude(jd);
var ayanamsa = SankrantiCalculator.LahiriAyanamsa(jd);
var tropical = SolarCalculator.TrueLongitude(jd);

Console.WriteLine($"Computed JD:        {jd.Value:F6}");
Console.WriteLine($"Nepal time:         {nepalTime:yyyy-MM-dd HH:mm:ss}");
Console.WriteLine($"Sidereal longitude: {sidereal:F6}°  (target: 210.000000°)");
Console.WriteLine($"Tropical longitude: {tropical:F6}°");
Console.WriteLine($"Lahiri ayanamsa:    {ayanamsa:F6}°");
Console.WriteLine($"Published (NPT):    2026-11-17 01:26:00  (01:11 IST + 15 min)");
Console.WriteLine($"Error:              {(nepalTime - new DateTime(2026, 11, 17, 1, 26, 0)).TotalMinutes:F1} minutes");

SolarAccuracyDiagnostic.CheckSolarAccuracy();



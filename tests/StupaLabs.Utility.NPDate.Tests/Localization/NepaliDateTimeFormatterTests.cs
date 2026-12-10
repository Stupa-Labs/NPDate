using StupaLabs.Utility.NPDate;
using Xunit;
using StupaLabs.Utility.NPDate.Localization;

namespace StupaLabs.Utility.NPDate.Tests.Localization;

[Trait("Category", "Localization")]
public class NepaliDateTimeFormatterTests
{
    private static readonly NepaliDateTime Dt = new(2082, 1, 1, 9, 5, 3);

    private static string Fmt(NepaliDateTime dt, string format)
    {
        Span<char> buf = stackalloc char[128];
        Assert.True(dt.TryFormat(buf, out int n, format));
        return new string(buf[..n]);
    }

    // ─────────────────────────────────────────────────────────────
    //  Default
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void EmptyFormat_UsesDefault()
        => Assert.Equal("2082-01-01", Fmt(Dt, ""));

    // ─────────────────────────────────────────────────────────────
    //  Year
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData("yyyy", "2082")]
    [InlineData("yy", "82")]
    [InlineData("yyyyyy", "208282")]
    public void Year_Tokens(string fmt, string expected)
        => Assert.Equal(expected, Fmt(Dt, fmt));

    // ─────────────────────────────────────────────────────────────
    //  Month
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData("MMMM", "Baishakh")]
    [InlineData("MMM", "Bai")]
    [InlineData("MM", "01")]
    [InlineData("M", "1")]
    public void Month_Tokens(string fmt, string expected)
        => Assert.Equal(expected, Fmt(Dt, fmt));

    // ─────────────────────────────────────────────────────────────
    //  Day
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData("dddd", "Monday")]  // 2025-04-14 is a Monday
    [InlineData("ddd", "Mon")]
    [InlineData("dd", "01")]
    [InlineData("d", "1")]
    public void Day_Tokens(string fmt, string expected)
        => Assert.Equal(expected, Fmt(Dt, fmt));

    // ─────────────────────────────────────────────────────────────
    //  Time
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData("HH", "09")]
    [InlineData("H", "9")]
    [InlineData("hh", "09")]
    [InlineData("h", "9")]
    [InlineData("mm", "05")]
    [InlineData("m", "5")]
    [InlineData("ss", "03")]
    [InlineData("s", "3")]
    [InlineData("tt", "AM")]
    public void Time_Tokens(string fmt, string expected)
        => Assert.Equal(expected, Fmt(Dt, fmt));

    [Fact]
    public void Hour_TwelveHour_PM()
    {
        var pm = new NepaliDateTime(2082, 1, 1, 15, 0, 0);
        Assert.Equal("03", Fmt(pm, "hh"));
        Assert.Equal("PM", Fmt(pm, "tt"));
    }

    [Fact]
    public void Hour_TwelveHour_Midnight()
    {
        var mid = new NepaliDateTime(2082, 1, 1, 0, 0, 0);
        Assert.Equal("12", Fmt(mid, "hh"));
        Assert.Equal("AM", Fmt(mid, "tt"));
    }

    [Fact]
    public void Hour_TwelveHour_Noon()
    {
        var noon = new NepaliDateTime(2082, 1, 1, 12, 0, 0);
        Assert.Equal("12", Fmt(noon, "hh"));
        Assert.Equal("PM", Fmt(noon, "tt"));
    }

    // ─────────────────────────────────────────────────────────────
    //  Composite
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Composite_English()
        => Assert.Equal("2082 Baishakh 01, Monday 09:05 AM",
                        Fmt(Dt, "yyyy MMMM dd, dddd HH:mm tt"));

    // ─────────────────────────────────────────────────────────────
    //  Devanagari mode (N flag)
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Devanagari_Year()
        => Assert.Equal("२०८२", Fmt(Dt, "yyyyN"));

    [Fact]
    public void Devanagari_Month()
        => Assert.Equal("बैशाख", Fmt(Dt, "MMMMN"));

    [Fact]
    public void Devanagari_DayName()
        => Assert.Equal("सोमबार", Fmt(Dt, "ddddN"));

    [Fact]
    public void Devanagari_Composite()
        => Assert.Equal("२०८२ बैशाख ०१", Fmt(Dt, "yyyy MMMM ddN"));

    [Fact]
    public void Devanagari_AMPM()
    {
        Assert.Equal("पूर्वाह्न", Fmt(Dt, "ttN"));
        var pm = new NepaliDateTime(2082, 1, 1, 15, 0, 0);
        Assert.Equal("अपराह्न", Fmt(pm, "ttN"));
    }

    [Fact]
    public void Devanagari_NPosition_DoesNotAffectPosition()
        => Assert.Equal("२०८२ बैशाख ०१", Fmt(Dt, "Nyyyy MMMM dd"));

    // ─────────────────────────────────────────────────────────────
    //  Escape
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Escaped_YearLiteral()
    {
        // \y → literal 'y', then yyyy → 2082
        Assert.Equal("y2082y", Fmt(Dt, "\\yyyyyy"));  // this was my intent but wrong format
    }

    [Fact]
    public void Escaped_BS_Suffix()
        => Assert.Equal("2082 BS", Fmt(Dt, "yyyy \\B\\S"));

    // ─────────────────────────────────────────────────────────────
    //  Convenience methods
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void ToNepaliString_Default()
        => Assert.Equal("२०८२ बैशाख ०१", Dt.ToNepaliString());

    [Fact]
    public void ToNepaliString_Custom()
        => Assert.Equal("२०८२-०१-०१", Dt.ToNepaliString("yyyy-MM-dd"));

    [Fact]
    public void GetMonthName_Direct()
    {
        Assert.Equal("Baishakh", Dt.GetMonthName());
        Assert.Equal("बैशाख", Dt.GetMonthName(nepali: true));
    }

    [Fact]
    public void GetDayName_Direct()
    {
        Assert.Equal("Monday", Dt.GetDayName());
        Assert.Equal("सोमबार", Dt.GetDayName(nepali: true));
    }

    // ─────────────────────────────────────────────────────────────
    //  Buffer overflow
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void BufferTooSmall_ReturnsFalse()
    {
        Span<char> buf = stackalloc char[3];
        Assert.False(Dt.TryFormat(buf, out _, "yyyy"));
    }

    [Fact]
    public void Negative_Value_Returns_False()
    {
        Span<char> buffer = stackalloc char[16];
        int position = 0;
        var method = typeof(NepaliDateTimeFormatter).GetMethod("TryWriteInt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        var writer = (IntegerWriter)method.CreateDelegate(typeof(IntegerWriter));
        Assert.False(writer(buffer, ref position, -1, 1, false));
    }

    private delegate bool IntegerWriter(Span<char> destination, ref int position, int value, int digits, bool devanagari);
    // Warmup: 100,000 iterations is enough to trigger every JIT tier-up stage,
    // including TieredPGO recompilation. With AggressiveOptimization on TryFormat,
    // this becomes 0 iterations needed, but we keep it generous to prove stability.
    private static long MeasureAllocated(NepaliDateTime dt, char[] buf, string fmt, int iterations = 10_000)
    {
        for (int i = 0; i < 100_000; i++)
            dt.TryFormat(buf, out _, fmt);

        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < iterations; i++)
            dt.TryFormat(buf, out _, fmt);
        long after = GC.GetAllocatedBytesForCurrentThread();
        return after - before;
    }

    [Fact]
    public void TryFormat_Allocation_FreeInSteadyState()
    {
        char[] buf = new char[64];
        const string Format = "yyyy MMMM dd dddd HH:mm:ss tt";
        var dt = new NepaliDateTime(2083, 8, 13, 9, 49, 3);

        // Warmup: well past Tier-1 JIT recompilation threshold.
        for (int i = 0; i < 10_000; i++)
            dt.TryFormat(buf, out _, Format);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long before = GC.GetTotalAllocatedBytes(precise: true);
        for (int i = 0; i < 100_000; i++)
            dt.TryFormat(buf, out _, Format);
        long after = GC.GetTotalAllocatedBytes(precise: true);

        long allocated = after - before;
        // 8 KB slack = 0.08 B/call. Catches real allocations (min 24B) without JIT noise.
        Assert.True(allocated < 8192, $"TryFormat allocated {allocated} B over 100K calls.");
    }

    [Fact]
    public void ZeroAllocated_EveryToken()
    {
        var buf = new char[64];
        var formats = new[]
        {
        "yyyy", "yy", "MMMM", "MMM", "MM", "M",
        "dddd", "ddd", "dd", "d",
        "HH", "H", "hh", "h", "mm", "m", "ss", "s", "tt",
        "yyyy MMMM dd dddd HH:mm:ss tt",
        "yyyy-MM-dd",
        "yyyy MMMM ddN",
    };

        var failures = new System.Collections.Generic.List<string>();
        foreach (var fmt in formats)
        {
            long bytes = MeasureAllocated(Dt, buf, fmt);
            if (bytes >= 500)
                failures.Add($"  \"{fmt}\" → {bytes} B over 10K = {bytes / 10_000.0:F3} B/call");
        }

        Assert.True(failures.Count == 0,
            "Formats with non-zero allocation after warmup:\n" + string.Join("\n", failures));
    }
    // ─────────────────────────────────────────────────────────────
    //  ToString interface
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void ToString_NoFormat_IsIso()
        => Assert.Equal("2082-01-01", Dt.ToString());

    [Fact]
    public void ToString_WithFormat()
        => Assert.Equal("2082 Baishakh", Dt.ToString("yyyy MMMM"));
}

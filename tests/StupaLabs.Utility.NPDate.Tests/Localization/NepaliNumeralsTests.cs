using StupaLabs.Utility.NPDate.Localization;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Localization;

[Trait("Category", "Localization")]
public class NepaliNumeralsTests
{
    [Theory]
    [InlineData('0', '०')]
    [InlineData('1', '१')]
    [InlineData('5', '५')]
    [InlineData('9', '९')]
    public void ToDevanagari_Digit(char ascii, char dev)
    {
        Assert.Equal(dev, NepaliNumerals.ToDevanagari(ascii));
        Assert.Equal(ascii, NepaliNumerals.FromDevanagari(dev));
    }

    [Theory]
    [InlineData('a')]
    [InlineData(' ')]
    [InlineData('-')]
    public void ToDevanagari_NonDigit_PassesThrough(char c)
        => Assert.Equal(c, NepaliNumerals.ToDevanagari(c));

    [Theory]
    [InlineData(0L, "०")]
    [InlineData(1L, "१")]
    [InlineData(42L, "४२")]
    [InlineData(2082L, "२०८२")]
    [InlineData(1_000_000L, "१००००००")]
    public void ToDevanagari_Integer(long value, string expected)
        => Assert.Equal(expected, NepaliNumerals.ToDevanagari(value));

    [Fact]
    public void ToDevanagari_Negative()
        => Assert.Equal("-४२", NepaliNumerals.ToDevanagari(-42L));

    [Fact]
    public void ToDevanagari_String_MixedContent()
        => Assert.Equal("२०८२-०१-०१", NepaliNumerals.ToDevanagari("2082-01-01"));

    [Theory]
    [InlineData("०", 0L)]
    [InlineData("२०८२", 2082L)]
    [InlineData("2082", 2082L)]
    [InlineData("-४२", -42L)]
    [InlineData("-42", -42L)]
    [InlineData("१२३४५६७८९०", 1234567890L)]
    public void TryParse_AcceptsBothScripts(string input, long expected)
    {
        Assert.True(NepaliNumerals.TryParse(input, out long v));
        Assert.Equal(expected, v);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("12x")]
    [InlineData("-")]
    public void TryParse_Invalid_ReturnsFalse(string input)
        => Assert.False(NepaliNumerals.TryParse(input, out _));

    [Fact]
    public void TryFormat_BufferTooSmall_ReturnsFalse()
    {
        Span<char> buf = stackalloc char[3];   // needs 4 for "२०८२"
        Assert.False(NepaliNumerals.TryFormat(2082L, buf, out _));
    }

    [Fact]
    public void TryFormat_BufferExact_ReturnsTrue()
    {
        Span<char> buf = stackalloc char[4];
        Assert.True(NepaliNumerals.TryFormat(2082L, buf, out int n));
        Assert.Equal(4, n);
        Assert.Equal("२०८२", new string(buf));
    }

    [Fact]
    public void RoundTrip_ThroughParseAndFormat()
    {
        for (long v = 0; v < 1000; v += 37)
        {
            string s = NepaliNumerals.ToDevanagari(v);
            Assert.True(NepaliNumerals.TryParse(s, out long parsed));
            Assert.Equal(v, parsed);
        }
    }
}

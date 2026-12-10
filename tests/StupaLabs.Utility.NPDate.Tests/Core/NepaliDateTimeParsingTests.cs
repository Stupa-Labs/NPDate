using System.Text.Json;
using StupaLabs.Utility.NPDate;

namespace StupaLabs.Utility.NPDate.Tests.Core;

[Trait("Category", "Parsing")]
public class NepaliDateTimeParsingTests
{
    [Fact]
    public void Parse_SupportedFormats_ParsesComponents()
    {
        string[] inputs =
        {
            "2082-01-05", "2082-1-5", "2082/01/05", "2082/1/5", "2082.01.05", "2082.1.5",
            "2082-01-05 12:34:56", "2082-01-05T12:34:56", "2082-01-05T12:34:56.123",
            "2082-01-05 12:34:56.1234567", "2082-01-05 01:02:03 AM", "2082-01-05 01:02:03 PM",
            "2082 Baishakh 05", "05 Baishakh 2082", "2082 Bai 05", "२०८२-०१-०५",
            "२०८२/१/५", "२०८२.०१.०५", "२०८२ बैशाख ०५", "०५ बैशाख २०८२", "2082 बैशाख ०५",
            "2082-01-05T00:00:00.0000001", "2082-01-05 01:02:03.4", "2082-01-05 01:02:03.45",
            "2082-01-05 01:02:03.456", "2082-01-05 01:02:03.4567", "2082-01-05 01:02:03.45678"
        };
        foreach (string input in inputs)
        {
            Assert.True(NepaliDateTime.TryParse(input, out var value), $"Could not parse input: {input}");
            Assert.Equal(2082, value.Year);
            Assert.Equal(1, value.Month);
            Assert.Equal(5, value.Day);
        }
    }

    [Fact]
    public void Parse_ToString_RoundTripsRandomDates()
    {
        var random = new Random(2082);
        for (int i = 0; i < 100; i++)
        {
            var date = new DateOnly(random.Next(1943, 3000), random.Next(1, 13), 1).AddDays(random.Next(0, 27));
            var value = NepaliDateTime.FromAdDate(date);
            Assert.Equal(value, NepaliDateTime.Parse(value.ToString()));
        }
    }

    [Fact]
    public void TryParse_InvalidInput_ReturnsFalse() => Assert.False(NepaliDateTime.TryParse("not a date", out _));

    [Theory]
    [InlineData("2083/8/9 14:35", 2083, 8, 9, 14, 35)]
    [InlineData("२०८३/०८/०९ १४:३५", 2083, 8, 9, 14, 35)]
    public void Parse_TimeWithoutSeconds_AcceptsAsciiAndDevanagari(string input, int y, int m, int d, int h, int minute)
    {
        var parsed = NepaliDateTime.Parse(input);
        Assert.Equal(y, parsed.Year);
        Assert.Equal(m, parsed.Month);
        Assert.Equal(d, parsed.Day);
        Assert.Equal(h, parsed.Hour);
        Assert.Equal(minute, parsed.Minute);
    }

    [Theory]
    [InlineData("2082-01-05 01:02:03 AM", 1)]
    [InlineData("2082-01-05 01:02:03 PM", 13)]
    [InlineData("2082-01-05 12:02:03 AM", 0)]
    [InlineData("2082-01-05 12:02:03 PM", 12)]
    public void Parse_TwelveHourTime_ConvertsMeridiem(string input, int expectedHour)
        => Assert.Equal(expectedHour, NepaliDateTime.Parse(input).Hour);

    [Theory]
    [InlineData("2082-01-05 25:00:00")]
    [InlineData("2082-01-05 12:60:00")]
    [InlineData("2082-01-05 12:00:60")]
    public void TryParse_InvalidTime_ReturnsFalse(string input)
        => Assert.False(NepaliDateTime.TryParse(input, out _));

    [Fact]
    public void Json_RoundTripsRandomDates()
    {
        var random = new Random(8200);
        for (int i = 0; i < 100; i++)
        {
            var date = new DateOnly(random.Next(1943, 3000), random.Next(1, 13), 1).AddDays(random.Next(0, 27));
            var value = NepaliDateTime.FromDateTime(date.ToDateTime(new TimeOnly(random.Next(24), random.Next(60), random.Next(60), random.Next(1000))));
            Assert.Equal(value, JsonSerializer.Deserialize<NepaliDateTime>(JsonSerializer.Serialize(value)));
        }
    }
}

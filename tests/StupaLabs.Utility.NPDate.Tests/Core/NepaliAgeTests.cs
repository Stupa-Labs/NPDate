using StupaLabs.Utility.NPDate;

namespace StupaLabs.Utility.NPDate.Tests.Core;

public sealed class NepaliAgeTests
{
    [Fact]
    public void Age_OnSameDay_IsZero()
    {
        var date = new NepaliDateTime(2083, 8, 9);
        Assert.Equal(new NepaliAge(0, 0, 0), NepaliAge.Between(date, date));
    }

    [Fact]
    public void Age_OnFirstBirthday_IsOneYear()
    {
        var birth = new NepaliDateTime(2078, 8, 9);
        var birthday = new NepaliDateTime(2079, 8, 9);
        Assert.Equal(new NepaliAge(1, 0, 0), NepaliAge.Between(birth, birthday));
    }

    [Fact]
    public void Age_OneDayBeforeBirthday_BorrowsPreviousMonthLength()
    {
        var birth = new NepaliDateTime(2078, 8, 9);
        var dayBefore = new NepaliDateTime(2079, 8, 8);
        var age = NepaliAge.Between(birth, dayBefore);
        Assert.Equal(0, age.Years);
        Assert.Equal(11, age.Months);
        Assert.Equal(NepaliDateTime.GetMonthLength(2079, 7) - 1, age.Days);
    }

    [Fact]
    public void Age_AccountsForTimeOfDayAroundBirthday()
    {
        var birth = new NepaliDateTime(2078, 8, 9, 10, 0, 0);
        var before = new NepaliDateTime(2079, 8, 9, 9, 0, 0);
        var after = new NepaliDateTime(2079, 8, 9, 11, 0, 0);

        Assert.Equal(0, NepaliAge.Between(birth, before).Years);
        Assert.Equal(1, NepaliAge.Between(birth, after).Years);
    }

    [Fact]
    public void Age_FromLongMonthToShorterMonth_RemainsNonNegative()
    {
        int longMonthDay = NepaliDateTime.GetMonthLength(2080, 2);
        int shorterMonthDay = NepaliDateTime.GetMonthLength(2081, 2);
        var birth = new NepaliDateTime(2080, 2, longMonthDay);
        var target = new NepaliDateTime(2081, 2, shorterMonthDay);

        var age = NepaliAge.Between(birth, target);
        Assert.True(age.Years >= 0 && age.Months >= 0 && age.Days >= 0);
        Assert.InRange(age.Months, 0, 11);
    }

    [Fact]
    public void Age_AcrossMonthAndYearBoundary_IsCorrect()
    {
        var from = new NepaliDateTime(2083, 12, 30);
        var to = new NepaliDateTime(2084, 1, 2);
        Assert.Equal(new NepaliAge(0, 0, 2), NepaliAge.Between(from, to));
    }

    [Fact]
    public void Age_ThrowsWhenEndIsEarlier()
    {
        var later = new NepaliDateTime(2083, 8, 9);
        var earlier = new NepaliDateTime(2082, 8, 9);
        Assert.Throws<ArgumentException>(() => NepaliAge.Between(later, earlier));
    }

    [Fact]
    public void AgeAtAndGetAge_ReturnSameBreakdown()
    {
        var birth = new NepaliDateTime(2070, 2, 15);
        var target = new NepaliDateTime(2083, 2, 15);
        Assert.Equal(new NepaliAge(13, 0, 0), target.AgeAt(birth));
        Assert.Equal(target.AgeAt(birth), birth.GetAge(target));
    }

    [Fact]
    public void Age_ReconstructionIsWithinOneDayAcrossSampledMonths()
    {
        var birth = new NepaliDateTime(2070, 1, 1);
        for (int year = 2070; year <= 2085; year++)
        for (int month = 1; month <= 12; month++)
        {
            var target = new NepaliDateTime(year, month, 1);
            var age = NepaliAge.Between(birth, target);
            var reconstructed = birth.AddYears(age.Years).AddMonths(age.Months).AddDays(age.Days);
            Assert.True((reconstructed - target).Duration() <= TimeSpan.FromDays(1),
                $"Age reconstruction differed for {target}: {age}, reconstructed {reconstructed}.");
        }
    }

    [Fact]
    public void Age_EqualityAndConstructorValidation_Work()
    {
        Assert.Equal(new NepaliAge(2, 3, 4), new NepaliAge(2, 3, 4));
        Assert.NotEqual(new NepaliAge(2, 3, 4), new NepaliAge(2, 3, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new NepaliAge(0, 12, 0));
    }
}

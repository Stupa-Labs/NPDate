using StupaLabs.Utility.NPDate;

namespace StupaLabs.Utility.NPDate.Tests;

public sealed class UsageScenarioTests
{
    [Fact]
    public void Scenario_DatePicker_RendersCurrentMonth()
    {
        var today = new NepaliDateTime(2083, 8, 9);
        var firstOfMonth = new NepaliDateTime(today.Year, today.Month, 1);

        Assert.InRange(firstOfMonth.DayOfWeek, DayOfWeek.Sunday, DayOfWeek.Saturday);
        var days = NepaliDateTime.GetDaysInMonth(today.Year, today.Month).ToList();
        Assert.Equal(today.DaysInMonth, days.Count);
    }

    [Fact]
    public void Scenario_School_StudentAgeForEnrollment()
    {
        var birth = new NepaliDateTime(2070, 2, 15);
        var enrollment = new NepaliDateTime(2083, 2, 15);

        Assert.Equal(new NepaliAge(13, 0, 0), enrollment.AgeAt(birth));
    }

    [Fact]
    public void Scenario_School_AdmissionDeadlineMath()
    {
        var today = new NepaliDateTime(2083, 8, 9);
        var deadline = new NepaliDateTime(2083, 8, 25);

        Assert.Equal(16, (int)(deadline - today).TotalDays);
        Assert.False(today > deadline);
    }

    [Fact]
    public void Scenario_FiscalYearReportRange()
    {
        const int fiscalYear = 2083;
        var start = NepaliFiscalYear.FiscalYearStart(fiscalYear);
        var end = NepaliFiscalYear.FiscalYearEnd(fiscalYear);
        var admitted = new NepaliDateTime(2083, 8, 9);

        Assert.True(admitted >= start && admitted <= end);
        Assert.Equal(fiscalYear, NepaliFiscalYear.GetFiscalYear(admitted));
    }

    [Fact]
    public void Scenario_InputValidationAndParsing()
    {
        Assert.True(NepaliDateTime.IsValid(2083, 8, 9));
        Assert.False(NepaliDateTime.IsValid(2083, 8, 32));
        Assert.True(NepaliDateTime.TryParse("2083-08-09", out _));
        Assert.False(NepaliDateTime.TryParse("2083-08-32", out _));
    }

    [Fact]
    public void Scenario_SortStudentsByBirthdate()
    {
        var students = new[]
        {
            (name: "A", birth: new NepaliDateTime(2070, 5, 15)),
            (name: "B", birth: new NepaliDateTime(2070, 1, 15)),
            (name: "C", birth: new NepaliDateTime(2070, 8, 15))
        };

        Array.Sort(students, (left, right) => left.birth.CompareTo(right.birth));

        Assert.Equal("B", students[0].name);
        Assert.Equal("A", students[1].name);
        Assert.Equal("C", students[2].name);
    }
}

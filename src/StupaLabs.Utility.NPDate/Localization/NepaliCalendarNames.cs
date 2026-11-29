using System;

namespace StupaLabs.Utility.NPDate.Localization;

/// <summary>Month and weekday names in English (Romanized) and Nepali (Devanagari).</summary>
public static class NepaliCalendarNames
{
    private static readonly string[] _monthsEnglish =
    {
        "Baishakh", "Jestha", "Ashadh", "Shrawan",
        "Bhadra", "Ashwin", "Kartik", "Mangsir",
        "Poush", "Magh", "Falgun", "Chaitra"
    };

    private static readonly string[] _monthsEnglishAbbr =
    {
        "Bai", "Jes", "Asa", "Shr",
        "Bha", "Asw", "Kar", "Man",
        "Pou", "Mag", "Fal", "Cha"
    };

    private static readonly string[] _monthsNepali =
    {
        "बैशाख", "जेठ", "असार", "साउन",
        "भदौ", "असोज", "कात्तिक", "मंसिर",
        "पुष", "माघ", "फाल्गुन", "चैत"
    };

    private static readonly string[] _daysEnglish =
    {
        "Sunday", "Monday", "Tuesday", "Wednesday",
        "Thursday", "Friday", "Saturday"
    };

    private static readonly string[] _daysEnglishAbbr =
    {
        "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"
    };

    private static readonly string[] _daysNepali =
    {
        "आइतबार", "सोमबार", "मंगलबार", "बुधबार",
        "बिहीबार", "शुक्रबार", "शनिबार"
    };

    /// <summary>
    /// Month name. <paramref name="month"/> is 1–12 (1 = Baishakh).
    /// Nepali mode returns the full Devanagari name; abbreviated is a no-op for Nepali
    /// because Devanagari month abbreviations are not standardised.
    /// </summary>
    public static string GetMonthName(int month, bool nepali = false, bool abbreviated = false)
    {
        if ((uint)(month - 1) >= 12u)
            throw new ArgumentOutOfRangeException(nameof(month), "Month must be 1–12.");
        if (nepali) return _monthsNepali[month - 1];
        return abbreviated ? _monthsEnglishAbbr[month - 1] : _monthsEnglish[month - 1];
    }

    /// <summary>Weekday name. Nepali mode returns the full Devanagari name.</summary>
    public static string GetDayName(DayOfWeek dayOfWeek, bool nepali = false, bool abbreviated = false)
    {
        int i = (int)dayOfWeek;
        if (nepali) return _daysNepali[i];
        return abbreviated ? _daysEnglishAbbr[i] : _daysEnglish[i];
    }
}
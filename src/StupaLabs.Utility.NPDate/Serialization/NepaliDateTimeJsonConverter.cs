using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StupaLabs.Utility.NPDate.Serialization;

/// <summary>Serializes BS dates as ISO-like strings without converting the calendar system.</summary>
public sealed class NepaliDateTimeJsonConverter : JsonConverter<NepaliDateTime>
{
    /// <inheritdoc />
    public override NepaliDateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String) throw new JsonException("Expected a BS date string.");
        return NepaliDateTimeParsing.Parse(reader.GetString() ?? string.Empty);
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, NepaliDateTime value, JsonSerializerOptions options)
    {
        Span<char> buffer = stackalloc char[32];
        ReadOnlySpan<char> format = value.TimeOfDay == TimeSpan.Zero ? "yyyy-MM-dd" : "yyyy-MM-ddTHH:mm:ss.fffffff";
        if (!value.TryFormat(buffer, out int written, format)) throw new JsonException("Unable to format BS date.");
        writer.WriteStringValue(buffer[..written]);
    }
}

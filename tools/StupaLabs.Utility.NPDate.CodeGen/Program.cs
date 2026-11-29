using System.IO;
using System.Text;
using StupaLabs.Utility.NPDate.Calendar;

bool verify = args.Contains("--verify", StringComparer.Ordinal);
var values = new int[BsLookupTable.TotalBsYears * 12 + 1];
for (int year = BsLookupTable.MinBsYear; year <= BsLookupTable.MaxBsYear; year++)
{
    var starts = BsMonthBuilder.ComputeMonthStarts(year);
    int offset = (year - BsLookupTable.MinBsYear) * 12;
    for (int month = 0; month < 12; month++) values[offset + month] = starts[month].DayNumber;
    values[offset + 12] = starts[12].DayNumber;
}
var libraryRoot = Path.Combine("src", "StupaLabs.Utility.NPDate");
var binaryPath = Path.Combine(libraryRoot, "Calendar", "bs-month-starts.bin");
using var binaryStream = new MemoryStream();
using (var writer = new BinaryWriter(binaryStream, Encoding.UTF8, leaveOpen: true))
    foreach (int value in values) writer.Write(value);
byte[] binaryData = binaryStream.ToArray();

var modern = new List<int>(101 * 12);
for (int year = 2000; year <= 2099; year++)
{
    var starts = BsMonthBuilder.ComputeMonthStarts(year);
    for (int month = 0; month < 12; month++) modern.Add(starts[month].DayNumber);
}
modern.Add(BsMonthBuilder.ComputeMonthStarts(2099)[12].DayNumber);

var source = new StringBuilder();
source.AppendLine("namespace StupaLabs.Utility.NPDate.Calendar;");
source.AppendLine();
source.AppendLine("/// <summary>Generated Gregorian day-number boundaries for the modern BS month table.</summary>");
source.AppendLine("internal static class GeneratedTable");
source.AppendLine("{");
source.AppendLine("    // Generated from BsMonthBuilder; BS 2050 overrides are annotated below and sourced from Hamro Patro.");
source.AppendLine("    internal static readonly int[] Data =");
source.AppendLine("    {");
for (int i = 0; i < modern.Count; i++)
{
    int year = 2000 + i / 12;
    int month = i % 12 + 1;
    if (year == 2050 && month == 1) source.AppendLine("        // Hamro Patro verified override: https://www.hamropatro.com/en/calendar/2050/1");
    if (year == 2050 && month == 2) source.AppendLine("        // Hamro Patro verified override: https://www.hamropatro.com/en/calendar/2050/2");
    if (year == 2050 && month == 12) source.AppendLine("        // Hamro Patro verified override: https://www.hamropatro.com/en/calendar/2050/12");
    source.AppendLine($"        {modern[i]},");
}
source.AppendLine("    };");
source.AppendLine("}");
var sourcePath = Path.Combine(libraryRoot, "Calendar", "GeneratedTable.cs");
if (verify)
{
    if (!File.Exists(binaryPath) || !File.ReadAllBytes(binaryPath).AsSpan().SequenceEqual(binaryData))
        throw new InvalidOperationException($"Generated month boundary resource is stale: {binaryPath}");
    if (!File.Exists(sourcePath) || File.ReadAllText(sourcePath) != source.ToString())
        throw new InvalidOperationException($"Generated modern month table is stale: {sourcePath}");
    Console.WriteLine($"Verified {values.Length} binary and {modern.Count} modern boundaries.");
}
else
{
    File.WriteAllBytes(binaryPath, binaryData);
    File.WriteAllText(sourcePath, source.ToString(), new UTF8Encoding(false));
    Console.WriteLine($"Wrote {values.Length} binary and {modern.Count} modern boundaries.");
}

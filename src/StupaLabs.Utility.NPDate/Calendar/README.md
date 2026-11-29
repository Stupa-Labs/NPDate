# Generated BS month boundaries

The calendar boundary data is checked in as readable C# source under `Generated/`; the package contains no opaque calendar data file.

- `PrecalculatedMonthStarts.Data.cs` contains 1,201 month boundaries for BS 2000–2099, including the Baishakh 1, 2100 sentinel.
- `AstronomicalMonthStarts.Data.cs` contains 32,413 boundaries covering BS 369–3069, including the exclusive final boundary for the full lookup table.

Each year is labeled in the generated files. The modern table includes notes for the cited BS 2050 Hamro Patro spot checks. Those checks do not establish that every modern month boundary has been independently verified; see [`docs/accuracy.md`](../../../docs/accuracy.md).

Regenerate both files from the repository root with:

```powershell
dotnet run -c Release --project tools/StupaLabs.Utility.NPDate.CodeGen/NPDate.CodeGen.csproj
```

Verify that checked-in generated source matches the current builder with:

```powershell
dotnet run -c Release --project tools/StupaLabs.Utility.NPDate.CodeGen/NPDate.CodeGen.csproj -- --verify
```

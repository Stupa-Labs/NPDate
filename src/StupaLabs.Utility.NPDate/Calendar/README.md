# Embedded BS month boundaries

`bs-month-starts.bin` stores 32,413 little-endian `Int32` Gregorian `DateOnly.DayNumber` values: one opening boundary for each month from BS 369-01 through BS 3069-12, plus the final exclusive boundary. The table is generated from the project's current `BsMonthBuilder` convention and embedded as a resource. Runtime initialization expands these boundaries into the packed day lookup table without solving astronomical crossings.

`GeneratedTable.cs` contains the 1,201 boundaries for BS 2000–2099. `BsMonthBuilder` uses this table for that range and falls back to astronomical computation elsewhere. It includes cited Hamro Patro overrides for BS 2050 Baishakh, Jestha, and Chaitra; see `PrecalculatedMonthStartsTests` for the corresponding checks. The rest of the modern boundaries are generated from the current calendar builder and have not all been independently checked against an almanac. See [`docs/accuracy.md`](../../docs/accuracy.md) for the scope of the accuracy statement.

To regenerate both the embedded full-range resource and modern C# table from the repository root, run `dotnet run -c Release --project tools/StupaLabs.Utility.NPDate.CodeGen/NPDate.CodeGen.csproj`. Regeneration uses current astronomy rules and current checked overrides, so changes to those rules require reviewing the resulting table and calendar fixtures.

# StupaLabs.Utility.NPDate

A .NET library for converting between Gregorian dates and the Bikram Sambat (Nepali) calendar.

```csharp
using StupaLabs.Utility.NPDate;

NepaliDateTime nepaliDate = new DateOnly(2026, 11, 25).ToNPDate();
Console.WriteLine(nepaliDate); // 2083-08-09
```

The library targets .NET 8. Accuracy limits and the checked calendar anchors are documented in [docs/accuracy.md](docs/accuracy.md).

Build and run tests from the repository root:

```powershell
dotnet build NPDate.slnx -c Release
dotnet test NPDate.slnx -c Release
```

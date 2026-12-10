# Phase 4 — NuGet restore diagnosis

## Project references and package sources

| Project | Package references | Project references |
|---|---|---|
| `src/StupaLabs.Utility.NPDate/StupaLabs.Utility.NPDate.csproj` | None | None |
| `tests/StupaLabs.Utility.NPDate.Tests/StupaLabs.Utility.NPDate.Tests.csproj` | `coverlet.collector` 6.0.0; `Microsoft.NET.Test.Sdk` 17.8.0; `xunit` 2.5.3; `xunit.runner.visualstudio` 2.5.3 | NPDate library |
| `tests/NPDate.Verification/NPDate.Verification.csproj` | `NepDate` 2.0.7; `Microsoft.NET.Test.Sdk` 17.8.0; `xunit` 2.5.3; `xunit.runner.visualstudio` 2.5.3 | NPDate library |
| `tools/GeneratePrecalcTable/GeneratePrecalcTable.csproj` | `NepDate` 2.0.7 | None |
| `tools/StupaLabs.Utility.NPDate.CodeGen/NPDate.CodeGen.csproj` | None | NPDate library |
| `benchmarks/StupaLabs.Utility.NPDate.Throughput/StupaLabs.Utility.NPDate.Throughput.csproj` | None | NPDate library |
| `benchmarks/StupaLabs.Utility.NPDate.Benchmarks/StupaLabs.Utility.NPDate.Benchmarks.csproj` | `BenchmarkDotNet` 0.15.8 | NPDate library |

No project declares `RestoreSources`, and no project declares its own `<Sources>` element. No SourceLink, GitInfo, MinVer, GitVersion, or other GitHub-fetching build package was found.

## Root NuGet.config

The repository has `NuGet.config` at its root. It clears inherited package sources and declares only `https://api.nuget.org/v3/index.json` with protocol version 3. There is no GitHub package source.

## Root cause and restore results

The earlier restore failure was caused by the sandbox's access restriction on the per-user config at `C:\Users\diwacreation\AppData\Roaming\NuGet\NuGet.Config`, not by a project package or a GitHub source. A normal restore in the sandbox reported:

```text
error : Failed to read NuGet.Config due to unauthorized access. Path: 'C:\Users\diwacreation\AppData\Roaming\NuGet\NuGet.Config'.
error : Access to the path 'C:\Users\diwacreation\AppData\Roaming\NuGet\NuGet.Config' is denied.
```

`dotnet restore` with permission to read that user config succeeded:

```text
Determining projects to restore...
Restored ...\src\StupaLabs.Utility.NPDate\StupaLabs.Utility.NPDate.csproj (in 80 ms).
5 of 6 projects are up-to-date for restore.
```

A fresh remote clone from `https://github.com/Stupa-Labs/NPDate.git` also restored successfully:

```text
Cloning into '<temp path>'...
Determining projects to restore...
Restored <temp>\tools\StupaLabs.Utility.NPDate.CodeGen\NPDate.CodeGen.csproj (in 116 ms).
Restored <temp>\src\StupaLabs.Utility.NPDate\StupaLabs.Utility.NPDate.csproj (in 106 ms).
Restored <temp>\benchmarks\StupaLabs.Utility.NPDate.Throughput\StupaLabs.Utility.NPDate.Throughput.csproj (in 116 ms).
Restored <temp>\benchmarks\StupaLabs.Utility.NPDate.Benchmarks\StupaLabs.Utility.NPDate.Benchmarks.csproj (in 476 ms).
Restored <temp>\tests\StupaLabs.Utility.NPDate.Tests\StupaLabs.Utility.NPDate.Tests.csproj (in 547 ms).
```

The repository library has **zero external dependencies**. Offline cache confirmation succeeded:

```text
dotnet restore src/StupaLabs.Utility.NPDate/StupaLabs.Utility.NPDate.csproj --source C:\Users\diwacreation\.nuget\packages --ignore-failed-sources
  Determining projects to restore...
  Restored ...\src\StupaLabs.Utility.NPDate\StupaLabs.Utility.NPDate.csproj (in 67 ms).
```

After the Phase 4 commits, a fresh local clone of the final committed tree (`d840486`) restored all seven solution projects:

```text
Cloning into '<temp>...NPDate-phase4-final-9d9c8477999a443594057c407e6c2c2d'...
done.
Fresh clone HEAD: d840486
  Determining projects to restore...
  Restored <temp>\src\StupaLabs.Utility.NPDate\StupaLabs.Utility.NPDate.csproj (in 79 ms).
  Restored <temp>\benchmarks\StupaLabs.Utility.NPDate.Throughput\StupaLabs.Utility.NPDate.Throughput.csproj (in 91 ms).
  Restored <temp>\tools\StupaLabs.Utility.NPDate.CodeGen\NPDate.CodeGen.csproj (in 91 ms).
  Restored <temp>\tools\GeneratePrecalcTable\GeneratePrecalcTable.csproj (in 208 ms).
  Restored <temp>\benchmarks\StupaLabs.Utility.NPDate.Benchmarks\StupaLabs.Utility.NPDate.Benchmarks.csproj (in 239 ms).
  Restored <temp>\tests\StupaLabs.Utility.NPDate.Tests\StupaLabs.Utility.NPDate.Tests.csproj (in 341 ms).
  Restored <temp>\tests\NPDate.Verification\NPDate.Verification.csproj (in 341 ms).
```

## Fix

No restore-source or package change was needed. The checked-in root `NuGet.config` already pins nuget.org and excludes GitHub sources. The failure reproduced only under the sandbox's per-user config access restriction; the clean remote-clone restore passed once run with permission to read the config. No `--ignore-failed-sources` workaround was added to build scripts.

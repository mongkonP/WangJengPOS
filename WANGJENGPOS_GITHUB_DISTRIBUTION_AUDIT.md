# WangJengPOS GitHub Distribution Audit

**Audit date:** 2026-12-01  
**Scope:** `WangJengPOS.Infrastructure`, `WangJengPOS.DeskTop`, `WangJengPOS.Web`, and the TORServices projects in their project-reference closure.  
**Mode:** Read-only. No source, project, SQL, or configuration files were changed. No Build, Restore, or Pack command was run for this audit. Existing `obj/project.assets.json` files were read only as snapshots; they are machine-generated and may be stale.

## Executive Summary

**The current tree is not ready to be cloned and built as a standalone public repository.** Infrastructure and Desktop have relative `ProjectReference` paths that escape the WangJengPOS root and expect a sibling `TORServices` source tree. Web has no dependency on Infrastructure and no TORServices dependency, so it is structurally separate but is not currently connected to the POS services.

The Infrastructure `appsettings.json` contains a plaintext password inside `ConnectionStrings:WangJengPOSDB`. Do not publish that file as-is. The three WangJengPOS projects target .NET 9, which Microsoft lists as out of support since **2026-11-10**. The WangJengPOS root also has no `.gitignore`, solution, README, or license file; no `.git` directory was present at audit time.

## 1. Dependency Inventory

### WangJengPOS projects

| Project | SDK / target | Direct project references | Direct package references |
|---|---|---|---|
| `WangJengPOS.Infrastructure` | `Microsoft.NET.Sdk`, `net9.0` | `TORServices.Core`, `TORServices.Data.Sql`, `TORServices.Foundation`, `TORServices.Systems` via `..\..\..\TORServices\src\...` | `Microsoft.EntityFrameworkCore.SqlServer 8.0.30` |
| `WangJengPOS.DeskTop` | `Microsoft.NET.Sdk`, `WinExe`, `net9.0-windows`, WinForms enabled | `TORServices.WinForms` via `..\..\..\TORServices\src\...`; `WangJengPOS.Infrastructure` via `..\WangJengPOS.Infrastructure\...` | None declared directly |
| `WangJengPOS.Web` | `Microsoft.NET.Sdk.Web`, `net9.0` | None | None declared directly; ASP.NET Core is supplied by the Web SDK/shared framework |

`WangJengPOS.Web` contains no source imports or project references to Infrastructure or TORServices. Its existing `project.assets.json` also records zero package and project libraries. It therefore does not currently use POS services or Infrastructure configuration.

### TORServices project closure

| TORServices project | Target framework(s) | Direct project references | Direct NuGet references |
|---|---|---|---|
| `TORServices.Foundation` | `net9.0` | — | — |
| `TORServices.Core` | `net9.0` | Foundation | — |
| `TORServices.Logging` | `net9.0` | — | `Microsoft.Extensions.Logging.Console 10.0.0` |
| `TORServices.Data.Sql` | `net9.0` | Logging | `Microsoft.Data.SqlClient 6.0.2`; `Microsoft.Data.Sqlite 10.0.12`; `System.Data.OleDb 10.0.11`; `System.Security.Cryptography.Pkcs 9.0.21` |
| `TORServices.Systems` | `netstandard2.0`, `net472`, `net48`, `net481`, `net6.0`, `net7.0`, `net8.0`, `net9.0` | — | `FuzzySharp 2.0.2`; `HtmlAgilityPack 1.13.1`; `Microsoft.Win32.Registry 5.0.0`; `NAudio 2.2.1`; `NAudio.Core 2.2.1`; `Newtonsoft.Json 13.0.4`; `System.Data.Common 4.3.0`; `System.Data.DataSetExtensions 4.5.0`; `System.Data.Odbc 9.0.10`; `System.Data.OleDb 9.0.10`; `System.Data.OracleClient 1.0.8`; `System.Data.SqlClient 4.9.0`; `System.Drawing.Common 9.0.6`; `System.Linq.Async 7.0.1`; `System.Net.Http 4.3.4`; `TagLibSharp 2.3.0`; `YoutubeExplode 6.6.2`; `YoutubeExplode.Converter 6.6.2` |
| `TORServices.DB` | `net9.0-windows`, WinForms enabled | — | `System.Data.Common 4.3.0`; `System.Data.Odbc 10.0.11`; `System.Data.OleDb 10.0.11`; `System.Data.SqlClient 4.9.1` |
| `TORServices.WinForms` | `net9.0-windows`, WinForms enabled | DB, Foundation, Core, Systems | None declared directly |

All referenced TORServices projects are located under `D:\DATA_MEGA\Coding\CSharp_DATA_Projects\TORServices\src\`. The transitive graph brings in all seven projects above; `TORServices.PDF`, `TORServices.Camera`, `TORServices.Barcode`, `TORServices.IDCard`, and `TORServices.KidsQuestion` are not in the WangJengPOS reference closure.

The existing restore snapshots resolve **136 package libraries for Infrastructure** and **137 for Desktop**, versus zero for Web. These counts include indirect and runtime-support libraries, not just packages declared in the project files. Examples include Entity Framework Core 8.0.30 and its relational/SQL Server packages, Microsoft.Data.SqlClient and Azure/identity dependencies, Microsoft.Extensions packages at 10.0.0, SQLitePCLRaw 2.1.12, and numerous `System.*` compatibility/runtime libraries. Desktop additionally resolves `NAudio.WinForms 2.2.1`; its combined graph selects `System.Data.Odbc 10.0.11` and `System.Data.SqlClient 4.9.1`, while Infrastructure’s snapshot selects 9.0.10 and 4.9.0 respectively.

### TORServices APIs used by WangJengPOS

| WangJengPOS consumer | Namespace / API | Observed use |
|---|---|---|
| Infrastructure repositories and services | `TORServices.Data.Sql.Interfaces` | `IRepository<T,TId>`, `IService<T,TId>`; each inherits `ICrud<T,TId>`. The CRUD signatures are synchronous: `GetAll(): List<T>`, `GetById(TId): T?`, `Insert(T): TId`, `Update(T): void`, `Delete(TId): void`. |
| Desktop login | `TORServices.WinForms` | Inherits `frmLogin_Base`; exposes/uses its `AuthenticationHandler` callback. No password-hash scheme is defined by this base API. |
| Desktop main window | `TORServices.WinForms` | Inherits `frmMain_Base`; uses the inherited database/setting menu controls. The base also provides `AddDatabaseMenuItem`, `OpenMdiForm<T>`, and virtual database actions. |
| Desktop table forms | `TORServices.WinForms` | Inherit `frmDatagrid_base`; override `ConfigureGrid`, `LoadData`, `SearchData`, `AddData`, `EditData`, `DeleteData`. The base exposes `dgv` and CRUD toolbar controls. |
| Desktop detail forms | `TORServices.WinForms` | Inherit `frmDatagrid_Detail`; override `SaveData`. |
| Web | — | No TORServices API is currently referenced. |

The TORServices projects’ root namespaces include `TORServices.WinForms`, `TORServices.DB`, `TORServices.Core`, `TORServices.Foundation`, `TORServices.Systems`, `TORServices.Data.Sql` / `TORServices.Data.Sql.Interfaces`, and `TORServices.Logging`. Only `TORServices.WinForms` and `TORServices.Data.Sql.Interfaces` are directly used in WangJengPOS source.

### Dependency graph

```mermaid
graph TD
  Desktop[WangJengPOS.DeskTop] --> Infra[WangJengPOS.Infrastructure]
  Desktop --> WinForms[TORServices.WinForms]
  Infra --> Core[TORServices.Core]
  Infra --> DataSql[TORServices.Data.Sql]
  Infra --> Foundation[TORServices.Foundation]
  Infra --> Systems[TORServices.Systems]
  DataSql --> Logging[TORServices.Logging]
  Core --> Foundation
  WinForms --> DB[TORServices.DB]
  WinForms --> Foundation
  WinForms --> Core
  WinForms --> Systems
  Web[WangJengPOS.Web]
```

`WangJengPOS.Web` is currently isolated from this graph.

## 2. TORServices Mapping

| Project | Path relative to TORServices `src` | Namespace(s) | Capability used by WangJengPOS |
|---|---|---|---|
| `TORServices.Foundation` | `TORServices.Foundation\TORServices.Foundation.csproj` | `TORServices.Foundation` | Transitive dependency of Core and WinForms; no direct WangJengPOS call identified. |
| `TORServices.Core` | `TORServices.Core\TORServices.Core.csproj` | `TORServices.Core` | Direct Infrastructure and transitive WinForms reference; no direct WangJengPOS call identified. |
| `TORServices.Logging` | `TORServices.Logging\TORServices.Logging.csproj` | `TORServices.Logging` | Transitive dependency of Data.Sql. |
| `TORServices.Data.Sql` | `TORServices.Data.Sql\TORServices.Data.Sql.csproj` | Includes `TORServices.Data.Sql.Interfaces` | CRUD contracts implemented/consumed by Infrastructure repositories and services. |
| `TORServices.Systems` | `TORServices.Systems\TORServices.Systems.csproj` | Includes `TORServices.Systems`, `TORServices.Maths`, `TORServices.Network`, and others | Direct Infrastructure and transitive WinForms dependency; no direct WangJengPOS call identified. |
| `TORServices.DB` | `TORServices.DB\TORServices.DB.csproj` | Includes `TORServices.DB` | Transitive WinForms dependency; no direct WangJengPOS call identified. |
| `TORServices.WinForms` | `TORServices.WinForms\TORServices.WinForms.csproj` | Includes `TORServices.WinForms` and child namespaces | Parent forms and their UI/base APIs used by Desktop. |

No ProjectReference outside these seven TORServices projects is required by the current WangJengPOS project graph.

## 3. NuGet Feasibility

### Static packability assessment

The listed TORServices projects use the standard SDK class-library project format and do not declare `IsPackable=false`; they appear eligible for SDK packing in principle. This was **not verified by running Pack**, and none of the project files contains explicit `PackageId`, `Version`, authors, description, repository, or package-license metadata. Existing assets show local project references with a `1.0.0` project version; that is not evidence that packages with those IDs/versions have been published.

| Candidate package | Assessment and package dependencies |
|---|---|
| `TORServices.Foundation` | Lowest-risk candidate: `net9.0`, no declared project or package dependencies. |
| `TORServices.Core` | `net9.0`; package dependency on `TORServices.Foundation`. |
| `TORServices.Logging` | `net9.0`; depends on `Microsoft.Extensions.Logging.Console 10.0.0`. |
| `TORServices.Data.Sql` | `net9.0`; depends on `TORServices.Logging` and four provider/crypto packages listed above. |
| `TORServices.DB` | `net9.0-windows`; provider package dependencies. Windows-specific package. |
| `TORServices.Systems` | Broad multi-target package with 18 direct package dependencies and legacy frameworks. Its project file has an unconditional `System.Windows.Forms` reference whose `HintPath` is `C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\System.Windows.Forms.dll`; this machine-specific path is a portability and pack/build risk. |
| `TORServices.WinForms` | `net9.0-windows`; depends on DB, Foundation, Core, and Systems. Its package will inherit their full dependency closure and is Windows-only. |

Suggested package IDs are the project names shown above, subject to ownership/uniqueness checks and explicit package metadata. Use a consistent SemVer policy and publish referenced packages before packages that depend on them (Foundation before Core; Logging before Data.Sql; DB/Core/Foundation/Systems before WinForms). Validate generated `.nuspec` dependency ranges and target-framework assets before publishing; project references do not by themselves prove the corresponding NuGet packages exist.

**Compatibility and versioning risks:** `WangJengPOS.Infrastructure` targets `net9.0` and Desktop targets `net9.0-windows`, while TORServices.WinForms and DB target `net9.0-windows`; Systems spans several legacy TFMs and net9. Mixed System.Data provider versions and .NET 8 EF Core versus .NET 10 Microsoft.Extensions dependencies should be tested after packaging. The current Microsoft support policy lists .NET 9 as out of support from November 10, 2026: [Microsoft .NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).

### Third-party package licensing

No WangJengPOS root `LICENSE` file or TORServices root license/NOTICE file was found (the TORServices root has a README). Before public source or package distribution, verify the license and redistribution obligations for every direct and transitive package in the resolved closure, and provide appropriate attribution/notices. In particular, review the SQL/provider packages, NAudio, YoutubeExplode and its converter, HtmlAgilityPack, Newtonsoft.Json, System.Drawing.Common, and Microsoft.Extensions/EF packages using their current upstream license metadata. This audit did not perform legal review or confirm package license terms.

## 4. GitHub Distribution Readiness

### Build inputs and paths

- Both Infrastructure and Desktop reference `..\..\..\TORServices\src\...`, which resolves to a sibling source tree outside the WangJengPOS root. A clone containing only WangJengPOS cannot resolve these references.
- No absolute Windows path was found in the WangJengPOS source/project/configuration files scanned outside generated `bin`/`obj`. The TORServices.Systems absolute .NET Framework reference path noted above is an exception inside the external dependency.
- No root solution file was found. A user would need to build the projects individually or later add a solution.
- Required repository source includes all three project directories and Infrastructure’s existing EF models/context and `Database\01_CreateDatabaseTables.sql` and `Database\02_SeedSampleData.sql`. The SQL scripts are deployment inputs; they do not supply a .NET project dependency.
- `efpt.config.json` is present and should be reviewed for developer-machine/database metadata before publishing.
- Existing `bin`, `obj`, and `project.assets.json` artifacts are local generated files and should not be committed.

### Configuration and secrets

- `WangJengPOS.Infrastructure\appsettings.json` has a non-empty SQL connection string at `ConnectionStrings:WangJengPOSDB`; the value contains a plaintext password. Its value is intentionally omitted from this report. Exclude it from public source and replace it with a safe template plus environment/user-secret configuration. If this credential has ever been published or shared, rotate it.
- The Infrastructure project copies `appsettings.json` to build/publish output, so publishing build output can expose the same credential.
- The Web appsettings and launch settings scanned did not show a connection string or sensitive-named configuration key; Web is not presently wired to Infrastructure.
- SQL schema/seed scripts contain `PasswordHash` schema/seed material. Review that it is test-only and not derived from real credentials before publishing.

### Repository hygiene and third-party files

- No `.git` directory was present at the WangJengPOS root during this audit.
- No root `.gitignore`, README, LICENSE, NOTICE, or solution file was found.
- Add exclusions for `bin/`, `obj/`, `.vs/`, user-specific IDE files, publish output, and NuGet package artifacts before first public commit. Explicitly exclude the real Infrastructure `appsettings.json` and any generated local configuration.
- Third-party package licensing and TORServices redistribution rights are unresolved; do not assume project source or package dependencies can be publicly redistributed without permission.

## 5. Recommended Architecture

### A. WangJengPOS consumes TORServices NuGet packages

**Advantages:** WangJengPOS can be cloned independently; TORServices source stays in its own repository; shared libraries can be versioned and maintained once; dependency versions become explicit and reproducible.

**Disadvantages/risks:** Requires package ownership, licensing, package metadata, publication/feed availability, and a complete tested package dependency graph. WinForms pulls the broad Systems and DB dependency closure. Package updates require coordinated versioning and compatibility validation. The Systems absolute HintPath and .NET 9 end-of-support require remediation/decision.

### B. Vendor the required TORServices source projects in the WangJengPOS repository

Vendor the current dependency closure (WinForms, DB, Core, Foundation, Systems, Data.Sql, Logging) under a clearly attributed directory, then keep project references inside the repository.

**Advantages:** One clone contains source dependencies; no separate TORServices source checkout or package feed is needed; source-level debugging and coordinated edits are straightforward.

**Disadvantages/risks:** Much larger repository and duplicated maintenance; TORServices updates must be merged manually; its broad package graph and machine-specific path remain; public distribution still requires source redistribution rights and third-party license compliance. This also conflicts with the goal of maintaining TORServices independently unless a deliberate vendoring policy is adopted.

### Recommendation

Prefer **A (versioned public NuGet packages)** for a durable standalone public repository, once the TORServices owners confirm redistribution rights and the package graph is corrected and validated. Start with the narrowest contracts package needed by Infrastructure rather than importing unnecessary dependency breadth if a future TORServices refactor is approved. Use B only if package publication is not viable and the required source licenses explicitly permit vendoring.

## 6. Risks and Migration Plan

### Key blockers

1. **Critical:** Plaintext database password in Infrastructure `appsettings.json`.
2. **Blocking:** Desktop and Infrastructure project references point outside the WangJengPOS repository.
3. **Functional gap:** Web has no Infrastructure project reference or service/configuration usage.
4. **Support:** All three WangJengPOS projects target out-of-support .NET 9; verify a supported target and compatibility with TORServices.
5. **Packaging:** TORServices packages have no explicit package identity/version/license metadata or evidence of publication.
6. **Portability:** TORServices.Systems contains an absolute .NET Framework reference path and broad dependencies.
7. **Governance:** Repository-level ignore, README, license, and TORServices redistribution permissions are absent/unconfirmed.

### Proposed sequence (requires approval; no changes made)

1. Confirm rights to publish TORServices source/packages and check third-party license obligations. Decide the public repository license.
2. Remove the real database credential from public configuration; rotate it if exposure occurred. Introduce a non-secret template and external configuration instructions. Add ignore rules before staging files.
3. Decide the supported .NET target and update/validate compatibility across WangJengPOS and TORServices.
4. Prepare TORServices packages in dependency order with explicit PackageId, SemVer, package metadata/license, and compatible target frameworks. Resolve the Systems absolute path and unnecessary package breadth. Pack and validate from a clean environment with no TORServices source checkout.
5. After package availability and validation, replace external ProjectReferences with version-pinned PackageReferences. Wire Web to Infrastructure only in an explicitly approved implementation phase.
6. Add a solution, README with SQL setup/configuration instructions, and Windows CI that clones the public repository without TORServices source, restores/builds all three projects, and verifies database setup separately.

## Audit Boundaries

This report is the only requested output. No ProjectReference, PackageReference, source, SQL script, configuration, or TORServices file was changed. No Build, Restore, or Pack command was run as part of this audit. The resolved package counts and dependency names above come from pre-existing `obj/project.assets.json` snapshots and should be revalidated in a clean clone after approval.

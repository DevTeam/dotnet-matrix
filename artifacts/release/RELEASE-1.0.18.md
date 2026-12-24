# .NET Matrix 1.0.18

Release date: 2026-12-24
Previous release: 1.0.17

Every benchmarked library that has a newer stable release is updated, two new categories were
added, and every published number comes from one complete run of the reports workflow on this
release's code (workflow run 51597647365, commit c91c11c).

## Highlights

- **Two new categories: Excel Spreadsheets and Expression Evaluation.** Excel Spreadsheets compares
  six XLSX libraries (ClosedXML, DocumentFormat.OpenXml, ExcelDataReader, MiniExcel, NPOI and
  Sylvan.Data.Excel) over seven scenarios; Expression Evaluation compares four formula parsers
  (NCalc, DynamicExpresso.Core, Jace and Flee) over six scenarios. Both have feature contracts in
  `workflows/feature-contracts/`.
- **8 packages updated** to their newest stable releases: `Blake3` 3.0 → 3.1, `Lamar` 16.0 → 17.0,
  `Mapster` 10.0.15 → 10.0.16, `MessagePack` 4.1.1 → 4.1.2, `Scriban` 7.6.2 → 7.7.0,
  `SimpleInjector` 5.6 → 5.7, `TinyCsvParser` 3.0.14 → 3.0.15 and `Ulid` 1.4.1 → 2.0.1.
- **Fresh statistics for all 19 categories.** 263 charts, 478 run configurations and all 19 category
  READMEs were regenerated from the imported, checksum-verified reports archive (SHA-256
  `472a91e587d9fdf01ddf0ca9f32b0dad61b9f2b5bab0ed53fe3dee181b30feb8`). Excel Spreadsheets and
  Expression Evaluation now have their first measurements.
- **WolverineFx stays at 6.66.0.** 7.4.2 repeats the 7.2.0 failure: the Production profile loads
  pre-generated handler code (`TypeLoadMode.Static`) and message-dispatch validation fails with
  `MissingPreBuiltTypesException` for its eight handlers.
- **Payload-size decision recorded.** `PayloadSizeBytes` stays recorded per result but never
  participates in charts or ratings.

## Libraries updated

| Package | From | To |
| --- | --- | --- |
| Blake3 | 3.0.4 | 3.1.0 |
| Lamar | 16.0.0 | 17.0.0 |
| Mapster | 10.0.15 | 10.0.16 |
| MessagePack | 4.1.1 | 4.1.2 |
| Scriban | 7.6.2 | 7.7.0 |
| SimpleInjector | 5.6.0 | 5.7.0 |
| TinyCsvParser | 3.0.14 | 3.0.15 |
| Ulid | 1.4.1 | 2.0.1 |

## New categories

| Category | Module id | Libraries | Scenarios |
| --- | --- | --- | --- |
| Excel Spreadsheets | `excel-spreadsheets` | ClosedXML, DocumentFormat.OpenXml, ExcelDataReader, MiniExcel, NPOI, Sylvan.Data.Excel | ReadRange, StreamRows, ReadCell, SheetList, WriteSheet, StreamWrite, FormulaCachedValue |
| Expression Evaluation | `expression-evaluation` | NCalc (with NCalc.LambdaCompilation), DynamicExpresso.Core, Jace, Flee | CompileExpression, EvaluateWithParameters, ReEvaluateCachedDelegate, BooleanCondition, CustomFunction, SyntaxErrorHandling |

## Libraries deliberately left behind

- **WolverineFx 7.4.2 and WolverineFx.RuntimeCompilation 7.4.2.** Since 7.0 the Production
  profile loads pre-generated handler code (`TypeLoadMode.Static`) and fails at host start with
  `MissingPreBuiltTypesException` for the eight Wolverine handlers of `Matrix.MessageDispatch`,
  so both stay at 6.66.0.
- **FlatSharp.Compiler 7.9.0.** The compiler requires the `FlatSharp` runtime of the same version,
  and the stable runtime exists only up to 7.5.1, so the library stays at 7.5.1.
- **NetFabric.Hyperlinq 2.4.0.** The stable release is older than the 3.0.0-beta9 in use and is
  unlisted; no newer stable release exists.

## Verification

- `build-solution`, `Matrix.Tests` (10/10) and `Matrix.Benchmark.Tests` pass with SDK 11.0.100,
  and the pre-existing `NU1608` and `PBN0022` warnings are unchanged.
- Feature validation passed for all affected categories; message-dispatch validation passes with
  WolverineFx 6.66.0.
- CI run 51597591811 on `c91c11c` and CI run 51608786208 on `1773a1a` on `master` are green.
- The reports workflow run 51597647365 completed all 19 jobs: discovery, 19 measured categories
  and the merge.
- The imported archive was validated against its manifest and SHA-256 checksum list before
  `reports/` changed; the evidence of the previous run was replaced and none was left stale.

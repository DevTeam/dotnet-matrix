# Category roadmap

This document records the current state of dotnet-matrix categories and the
candidates for expanding it. It captures reasoning and initial scope, but it is
not a feature contract for any category. The behavior of an implemented
category is owned by `workflows/feature-contracts/<module-id>.md`.

Before implementing a category:

1. Re-evaluate its libraries and current package versions.
2. Design and approve the English feature contract.
3. Follow [add-category.md](add-category.md).
4. Keep category-specific semantics inside its `Matrix.<Category>` project.

## Context

dotnet-matrix compares both feature support and runtime behavior. A suitable
category therefore needs:

- several independently useful .NET libraries;
- common operations with equivalent observable semantics;
- deterministic validation of every claimed feature;
- direct, strongly typed benchmark hot paths;
- meaningful time and allocation measurements;
- little or no external infrastructure;
- an explicit separation between preparation and measured work;
- clear rules for unsupported and non-applicable features.

Popularity alone is not sufficient. Categories in which libraries operate at
different abstraction levels, use incompatible output formats, or depend on
external services require additional care and should be implemented later.

## Implemented categories

Every implemented category has complete feature validation and benchmark
reports committed under `reports/<ReportDirectory>`.

Chart groups organise the overview charts. They no longer decide the rating,
which is scored across every scenario; see [rating.md](rating.md).

| Category | Module ID | Project | Libraries | Features | Chart groups |
| --- | --- | --- | ---: | ---: | --- |
| Dependency Injection | `dependency-injection` | `src/Matrix.DependencyInjection` | 23 | 15 | Basic, Advanced, Prepare |
| Object Mapping | `object-mapping` | `src/Matrix.ObjectMapping` | 4 | 10 | Basic, Advanced, Prepare |
| Validation | `validation` | `src/Matrix.Validation` | 3 | 10 | Basic, Object Graph, Rules, Prepare |
| JSON Serialization | `json-serialization` | `src/Matrix.JsonSerialization` | 3 | 14 | Basic, Nested, Collections, Advanced, Stream, Prepare |
| CSV Processing | `csv-processing` | `src/Matrix.CsvProcessing` | 3 | 10 | Read, Correctness, Throughput, Write |
| LINQ Queries | `linq-queries` | `src/Matrix.LinqQueries` | 6 | 18 | Core, Sources, Partitioning, Sequences, Advanced, Allocation-Free |
| Logging | `logging` | `src/Matrix.Logging` | 5 | 8 | Core, Structured, Prepare |
| ZIP Archives | `zip-archives` | `src/Matrix.ZipArchives` | 3 | 13 | Metadata, Read, Write, Advanced |
| Compression Codecs | `compression-codecs` | `src/Matrix.CompressionCodecs` | 6 | 6 | Compress, Decompress, Round Trip |
| Binary Serialization | `binary-serialization` | `src/Matrix.BinarySerialization` | 8 | 7 | Serialize, Deserialize, Round Trip |
| Identifiers | `identifiers` | `src/Matrix.Identifiers` | 10 | 8 | Generate, Convert, Time, Codec |
| Template Engines | `template-engines` | `src/Matrix.TemplateEngines` | 11 | 3 | Parse, Render |
| Hashing | `hashing` | `src/Matrix.Hashing` | 8 | 9 | Hash, Large Input, Streaming, Checksum, Wide Hash |
| Caching | `caching` | `src/Matrix.Caching` | 7 | 8 | Reads, Writes, Read Through, Lifetime |
| CLI Parsing | `cli-parsing` | `src/Matrix.CliParsing` | 10 | 10 | Parse, Options, Help, Errors |
| Message Dispatch | `message-dispatch` | `src/Matrix.MessageDispatch` | 7 | 8 | Dispatch, Notification, Pipeline, Generated, Setup |
| Excel Spreadsheets | `excel-spreadsheets` | `src/Matrix.ExcelSpreadsheets` | 6 | 7 | Read, Write |
| Expression Evaluation | `expression-evaluation` | `src/Matrix.ExpressionEvaluation` | 4 | 6 | Evaluate |
The planned first expansion sequence — Object Mapping, Validation, JSON
Serialization, CSV Processing, Logging — is complete. The category-neutral
execution framework in `src/Matrix`, the package-less baseline model, and
per-library partial report updates were delivered by that sequence and are now
documented in [add-category.md](add-category.md). Do not plan them again as
category work.

Adding a library to an implemented category is the cheapest contribution and
follows [add-library.md](add-library.md), not this document.

### Open items in implemented categories

- **Dependency Injection**: `Hand-coded` participates as a package-less
  baseline and is excluded from the rating through `MatrixRating`.
- **Object Mapping**: `Queryable Projection` was deliberately not implemented.
  A fair scenario requires a common LINQ provider and would otherwise measure
  more than the mapper. If it is implemented it enters the rating like every
  other scenario, so it has to be comparable before it is added.
- **Validation**: `Validot` was a candidate and remains unimplemented.
- **JSON Serialization**: `SpanJson` remains unimplemented. Binary formats stay
  out of this category by design. `BenchmarkResult.PayloadSizeBytes` is
  recorded per result in `reports/<ReportDirectory>/benchmarks.json`, but it
  does not participate in charts or ratings: by decision, payload size is
  informational only and never enters the rating.
- **CSV Processing**: the in-memory source of `Async Read` does not model
  external I/O scheduling, so the scenario measures the cost of the
  asynchronous path itself. It is recorded as a caveat on the scenario; both it
  and `Custom Conversion` count in the rating like every other scenario.
- **LINQ Queries**: among rated libraries, span-source support is limited to
  ZLinq and Hyperlinq, and the struct-predicate scenario is supported only by
  StructLinq. `GroupJoin`,
  `ToDictionary`, set-combination operators, `Chunk`, `Average`, and async
  variants are deliberately excluded. Hyperlinq 3.0.0-beta9 is a prerelease
  whose package omits its `Microsoft.Bcl.AsyncInterfaces` dependency;
  StructLinq 0.28.2 was last released in 2022.
- **Logging**: every scenario delivers to an equivalent in-memory sink, as
  required by its feature contract. Console, file, database, and network sinks
  remain out of scope because their I/O dominates library overhead.
- **ZIP Archives**: compressed writing compares the same deterministic corpus
  at nominal Deflate levels 1 and 6. `System.IO.Compression` exposes these as
  `Fastest` and `Optimal` rather than numeric ZIP levels. Filesystem extraction
  and asynchronous I/O remain out of scope.
- **Excel Spreadsheets**: EPPlus is excluded because its licence is Polyform
  Noncommercial 1.0.0. NPOI's binary package ships under the Open Source
  Maintenance Fee Agreement, which the category accepts explicitly through
  `AcceptNPOIOSMFLicense`; its source is Apache-2.0. ExcelDataReader reads
  only, MiniExcel and Sylvan.Data.Excel have no document-object writer, and
  ClosedXML and NPOI have no in-memory forward-only writer, so those
  combinations are recorded as `Unsupported` per scenario. Freeze panes,
  charts, pivot tables and number-format handling remain out of scope.
- **Expression Evaluation**: NCalc 7.7.0 is the project's redirect package for
  `NCalc.Core`; the official `NCalc.LambdaCompilation` 7.7.0 package is
  referenced as an integration dependency for the delegate scenarios. Jace
  returns `1`/`0` for boolean expressions and the adapter maps them to `bool`.
  Flee's context sets the invariant culture because its default decimal
  separator follows the current culture. String interpolation and LINQ
  expression trees remain out of scope.

## Next categories

The earlier candidates (Binary Serialization, Message Dispatch, CLI Parsing,
Template Engines, Caching) are implemented. Current candidates, in priority
order:

| Priority | Category | Initial assessment |
| ---: | --- | --- |
| 1 | Excel / XLSX | Strong library field; in-memory byte[] fixture like PDF Processing |
| 2 | Expression Evaluation | Implemented in the same batch |
| 3 | Markdown | Simple document → HTML/AST semantics; small, aging library pool |
| 4 | Result / Error types | Allocation-focused; abstraction levels differ too much |
| 5 | CRON expressions | Deterministic; few independent participants |
| 6 | JWT tokens | Three libraries; cryptography dominates the measurement |

### Excel / XLSX

Libraries considered: ClosedXML, MiniExcel, DocumentFormat.OpenXml, NPOI,
Sylvan.Data.Excel, ExcelDataReader. EPPlus excluded (Polyform Noncommercial),
SpreadsheetLight licence unverified. Implemented as Excel Spreadsheets.

### Expression Evaluation

Libraries considered: NCalc, DynamicExpresso.Core, Jace, Flee. AngouriMath
(symbolic) and Roslyn Scripting (C# compilation) are different abstraction
levels. Implemented as Expression Evaluation.

### Markdown

Candidate libraries: Markdig 1.8.0 (BSD-2), CommonMark.NET 0.15.1,
MarkdownSharp 2.0.5, MarkedNet 2.1.4, Markdown 2.2.1. Most are stale and GFM
extensions are unevenly supported; scope is fixable document → HTML and → AST.

### Result / Error types

Candidates: FluentResults, CSharpFunctionalExtensions, ErrorOr, Dunet,
LanguageExt.Core, OneOf. Abstraction levels differ (union types vs generator vs
full framework) and the operations are too cheap to separate from BDN noise.

### CRON expressions

Candidates: Cronos, NCrontab, TimeCrontab, Quartz, CronExpressionDescriptor.
Small number of comparable parsers; Quartz is a full scheduler.

### JWT tokens

Candidates: System.IdentityModel.Tokens.Jwt, jose-jwt, JWT. Three libraries;
cryptography dominates the measured work.

## Later or higher-risk categories

### HTTP Clients

Possible libraries include declarative and fluent clients. A reproducible
benchmark requires a local loopback server, fixed responses, connection reuse,
and explicit separation of request construction from network transport.

### Data Access / ORM

This is attractive but should be delayed. EF Core, Dapper, LINQ to DB, RepoDB,
and NHibernate operate at different abstraction levels. A local SQLite database
can make execution repeatable, but the contract must decide whether it measures
SQL construction, materialization, change tracking, identity maps, or raw data
access. A single overall rating would likely be misleading.

### Resilience

Potential features include retry, timeout, circuit breaker, fallback, hedging,
rate limiting, and composed pipelines. The contract is technically strong, but
the category should proceed only if enough independent, maintained libraries
provide equivalent strategies. Otherwise it risks becoming a comparison of one
dominant library with framework wrappers around the same implementation.

## Cross-category decisions

Before starting any category, answer these questions explicitly:

1. What observable result makes each feature supported?
2. Which preparation is allowed before the measured operation?
3. Which features are comparable enough to participate in ratings?
4. Does a hand-coded or framework baseline have meaningful semantics?
5. Are libraries at the same abstraction level?
6. Does the scenario require external infrastructure?
7. Does another metric, such as payload size or output durability, matter in
   addition to time and allocations?
8. Can every feature be validated without executing benchmarks?
9. Are async and sync operations truly comparable?
10. Which unsupported cases are `Unsupported`, and which are genuinely
    `NotApplicable`?

## Next action

The payload-size question is decided: `PayloadSizeBytes` is recorded per
result but never participates in charts or ratings. Adding libraries to the
thinnest implemented categories — CSV Processing, JSON Serialization,
Validation, Object Mapping and PDF Processing — is a smaller independent
improvement that can happen in parallel.

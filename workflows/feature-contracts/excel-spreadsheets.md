# Excel Spreadsheets feature contract

## Scope

The category compares .NET libraries that read and write XLSX workbooks over the
same in-memory bytes. Nothing touches the file system: workbooks are produced
and consumed as `byte[]` in memory, because a file system benchmark would
measure the storage device rather than the library.

Disk and network I/O, charting, pivot tables, conditional formatting, data
validation, macros, encryption, XLS/XLSB/CSV formats, and any operation whose
result depends on a system font, locale or external resource are outside scope.

## Participants

| Library | Role | Package | Version | Licence |
| --- | --- | --- | --- | --- |
| ClosedXML | reader and writer | `ClosedXML` | 0.105.1 | MIT |
| DocumentFormat.OpenXml | reader and writer | `DocumentFormat.OpenXml` | 3.5.1 | MIT |
| MiniExcel | reader and writer | `MiniExcel` | 2.0.1 | Apache-2.0 |
| NPOI | reader and writer | `NPOI` | 2.8.2 | Apache-2.0 |
| Sylvan.Data.Excel | reader and writer | `Sylvan.Data.Excel` | 0.5.8 | MIT |
| ExcelDataReader | reader only | `ExcelDataReader` | 3.9.0 | MIT |

EPPlus is excluded: its licence is Polyform Noncommercial 1.0.0. NPOI's source
is Apache-2.0, while its binary package ships under the Open Source Maintenance
Fee Agreement; the category accepts it explicitly, as it accepts PDFsharp's
AGPL in PDF Processing.

Sylvan.Data.Excel reads and writes XLSX, so it participates in the writing
scenarios through its `ExcelDataWriter`, whose input is a `DbDataReader`.
ExcelDataReader reads only and declares both writing scenarios unavailable.

## Shared reading fixture

Reading scenarios consume one deterministic workbook that is built once before
measurement and never inside it: `ExcelFixture.Bytes`, written with ClosedXML.

- Sheet `Data`: header row `Id, Name, Code, Value, Quantity, Active, Price,
  Score, Note` (columns `A`..`I`) and 1000 data rows. Row `i` (1-based) carries
  `Id = i`, `Name = name-{i-1:D4}`, `Code = C{i-1:D4}`, `Value = i * 7`,
  `Quantity = (i-1) % 10 + 1`, `Active = i` is odd, `Price = 10.25 + (i-1) *
  0.5`, `Score = (i-1) * 1.5`, `Note = note-{i-1:D4}`. There is no date
  column: a date cell is a serialized number whose interpretation depends on a
  number format, which would measure number-format handling rather than value
  reading.
- Sheet `Formulas`: `A1 = a`, `B1 = 10`, `C1 = 20`, `A2 = sum`, `B2` holds the
  formula `B1+C1` with the cached value `30`, `B3` holds the formula `B1*C1`
  with the cached value `200`.
- Sheet `Summary`: three text rows.

The workbook never recalculates in validation: formula cells are read through
their cached values.

## Shared writing model

Writing scenarios produce **their own** workbook from the shared model
`ExcelModel.Rows`: the same 1000 data rows as the reading fixture. No library
writes another library's bytes, and validation reads every produced workbook
back with ExcelDataReader. Write scenarios are compared on the work each
library performs for the same model, not on byte-identical output.

## Scenarios

The spreadsheet `Data` has 1001 rows including the header, and the stream
scenarios walk rows in row order with the library's forward-only reader or
worksheet row enumeration; they never build a random-access cell index.

1. **Read Range** (`ReadRange`): opens the fixture and reads sheet `Data`
   (`A1:I1001`) into a typed `SheetRow` list, header included in the result as
   the first row's names, and returns the number of data rows read (1000).
   Opening the workbook and materializing all rows is the measured work.
   Assertions: 1000 rows; row 1 and row 1000 carry the expected typed values for
   every column (int, string, bool, decimal and double columns included).
2. **Stream Rows** (`StreamRows`): opens the fixture and walks sheet `Data` in
   row order with the library's forward-only reader or worksheet row
   enumeration, adding `Value + Quantity` to a checksum without keeping row
   objects. Returns the checksum (`3_509_000`). Assertion: the checksum matches.
3. **Read Cell** (`ReadCell`): opens the fixture and reads the value of the
   single cell `D502` of sheet `Data` (integer `3507`) by address. Assertion:
   the value is 3507. MiniExcel, Sylvan.Data.Excel and ExcelDataReader are
   forward-only readers with no random-access API; reaching a cell by address
   would scan every preceding row (MiniExcel's `startCell` skips rows while
   streaming), which is a different operation, so all three declare the scenario
   `Unsupported`.
4. **Sheet List** (`SheetList`): opens the fixture and lists the worksheet names
   in workbook order, joined by `|` (`Data|Formulas|Summary`). Assertion: the
   names match.
5. **Write Sheet** (`WriteSheet`): builds a workbook in memory from
   `ExcelModel.Rows` on sheet `Data` with the header row and saves it to a
   `byte[]` through the library's document-object or in-memory writer.
   Assertion: ExcelDataReader reads back 1001 rows, the header and both boundary
   rows. MiniExcel and Sylvan.Data.Excel declare the scenario `Unsupported`
   because they have no document-object writer — only the forward-only writers
   of the next scenario. ExcelDataReader declares it `Unsupported` because it
   reads only.
6. **Stream Write** (`StreamWrite`): writes the same model to a `byte[]` with
   the library's forward-only or streaming writer. Assertion: the same read-back
   as Write Sheet. ClosedXML declares the scenario `Unsupported` because it has
   no forward-only writer and writes only through its in-memory `XLWorkbook`;
   NPOI declares it `Unsupported` because its streaming `SXSSFWorkbook` spills
   rows to temporary files on disk, which the in-memory contract excludes;
   ExcelDataReader declares it `Unsupported` because it reads only.
7. **Formula Cached Value** (`FormulaCachedValue`): opens the fixture and reads
   the cached values of the formula cells `B2` and `B3` of sheet `Formulas`
   without evaluating the formula, returning `30 + 200 = 230`. Assertion: the
   sum is 230.

## Rating

All seven scenarios are rated. Every scenario is deterministic, compares the
same observable result and does not depend on external infrastructure.

## Result meanings

- `Supported`: the implementation passes the semantic assertion above.
- `Unsupported`: the library cannot provide the required behavior; the reason is
  recorded on the feature declaration.
- `NotApplicable`: no scenario uses it — forward-only cell access is compared
  through Stream Rows instead.
- `Failed`: the adapter claims support but validation fails.

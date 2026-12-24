// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "StreamWrite",
    6,
    "Stream Write",
    "Writes the 1000-row workbook to a byte array with a forward-only streaming writer.")]
[FeatureUnavailable(
    LibraryCatalog.ClosedXml,
    FeatureStatus.Unsupported,
    "ClosedXML has no forward-only writer: it builds the whole XLWorkbook in memory, which is Write Sheet.")]
[FeatureUnavailable(
    LibraryCatalog.Npoi,
    FeatureStatus.Unsupported,
    "NPOI's streaming SXSSFWorkbook spills rows to temporary files on disk, which the in-memory contract excludes; its in-memory XSSFWorkbook is Write Sheet.")]
[FeatureUnavailable(
    LibraryCatalog.ExcelDataReader,
    FeatureStatus.Unsupported,
    "ExcelDataReader reads XLSX workbooks only and exposes no writing API.")]
public partial class StreamWrite : ExcelBenchmarkBase;

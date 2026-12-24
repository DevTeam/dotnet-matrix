// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "WriteSheet",
    5,
    "Write Sheet",
    "Builds the 1000-row workbook in memory through the document object model and saves it to a byte array.")]
[FeatureUnavailable(
    LibraryCatalog.MiniExcel,
    FeatureStatus.Unsupported,
    "MiniExcel has no document object model: it only streams rows forward into the output stream, which is Stream Write.")]
[FeatureUnavailable(
    LibraryCatalog.SylvanDataExcel,
    FeatureStatus.Unsupported,
    "Sylvan.Data.Excel has no document object model: its only writer is the forward-only ExcelDataWriter of Stream Write.")]
[FeatureUnavailable(
    LibraryCatalog.ExcelDataReader,
    FeatureStatus.Unsupported,
    "ExcelDataReader reads XLSX workbooks only and exposes no writing API.")]
public partial class WriteSheet : ExcelBenchmarkBase;

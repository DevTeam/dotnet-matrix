// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "ReadCell",
    3,
    "Read Cell",
    "Opens the fixture workbook and reads the single cell E502 of the Data sheet by address.")]
[FeatureUnavailable(
    LibraryCatalog.MiniExcel,
    FeatureStatus.Unsupported,
    "MiniExcel is a forward-only streaming reader: its startCell option skips rows while streaming rather than addressing a cell, so it has no random access comparable to a workbook object model.")]
[FeatureUnavailable(
    LibraryCatalog.SylvanDataExcel,
    FeatureStatus.Unsupported,
    "Sylvan.Data.Excel is a forward-only reader without random access; reaching E502 would scan every preceding row, which is Stream Rows rather than a cell lookup.")]
[FeatureUnavailable(
    LibraryCatalog.ExcelDataReader,
    FeatureStatus.Unsupported,
    "ExcelDataReader is a forward-only reader without random access; reaching E502 would scan every preceding row, which is Stream Rows rather than a cell lookup.")]
public partial class ReadCell : ExcelBenchmarkBase;

// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "SheetList",
    4,
    "Sheet List",
    "Opens the fixture workbook and lists the worksheet names in workbook order.")]
public partial class SheetList : ExcelBenchmarkBase;

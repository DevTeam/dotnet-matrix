// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "ReadRange",
    1,
    "Read Range",
    "Opens the fixture workbook and materializes the 1000 typed data rows of the Data sheet.")]
public partial class ReadRange : ExcelBenchmarkBase;

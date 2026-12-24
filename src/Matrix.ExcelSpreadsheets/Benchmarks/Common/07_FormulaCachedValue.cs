// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "FormulaCachedValue",
    7,
    "Formula Cached Value",
    "Opens the fixture workbook and reads the cached results of the B2 and B3 formula cells without evaluating the formulas.")]
public partial class FormulaCachedValue : ExcelBenchmarkBase;

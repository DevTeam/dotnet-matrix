// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "StreamRows",
    2,
    "Stream Rows",
    "Walks the Data sheet in row order with the forward-only reader or row enumeration and sums two integer columns.")]
public partial class StreamRows : ExcelBenchmarkBase;

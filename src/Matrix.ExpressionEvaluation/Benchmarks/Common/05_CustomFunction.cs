// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "CustomFunction",
    5,
    "Custom Function",
    "Evaluates Twice(a) with a = 8 where the registered custom function Twice(v) returns v * 2.")]
public partial class CustomFunction;

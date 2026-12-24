// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "EvaluateWithParameters",
    2,
    "Evaluate With Parameters",
    "Parses and evaluates (a + b) * 2 - a / 4 with a = 8 and b = 4 in one call, without a prepared delegate.")]
public partial class EvaluateWithParameters;

// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "BooleanCondition",
    4,
    "Boolean Condition",
    "Parses and evaluates the condition (a + b) > 10 with a = 8 and b = 4, returning true.")]
public partial class BooleanCondition;

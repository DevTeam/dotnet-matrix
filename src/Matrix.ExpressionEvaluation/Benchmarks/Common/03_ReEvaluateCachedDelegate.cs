// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "ReEvaluateCachedDelegate",
    3,
    "Re-evaluate Cached Delegate",
    "Invokes a delegate compiled once in setup with a = 8 and b = 4, measuring one delegate call.")]
public partial class ReEvaluateCachedDelegate;

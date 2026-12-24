// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "CompileExpression",
    1,
    "Compile Expression",
    "Compiles the constant expression (2 + 3) * 4 into a reusable delegate and invokes it once.")]
public partial class CompileExpression;

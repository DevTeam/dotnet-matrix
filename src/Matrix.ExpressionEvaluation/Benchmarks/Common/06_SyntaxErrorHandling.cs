// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MatrixFeature(
    "SyntaxErrorHandling",
    6,
    "Syntax Error Handling",
    "Evaluates the invalid expression 1 + * 2 and reports whether the library rejected it with a non-empty diagnostic.")]
public partial class SyntaxErrorHandling;

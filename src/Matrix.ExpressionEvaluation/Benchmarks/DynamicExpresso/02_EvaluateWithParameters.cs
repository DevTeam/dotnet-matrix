using DynamicExpresso;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class EvaluateWithParameters
{
    private readonly Interpreter _interpreter = new();

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.DynamicExpresso)]
    public double DynamicExpresso()
    {
        var result = _interpreter.Eval(
            ExpressionData.Formula,
            new Parameter("a", ExpressionData.A),
            new Parameter("b", ExpressionData.B));

        ExpressionChecks.Value(LibraryCatalog.DynamicExpresso, Convert.ToDouble(result), ExpressionData.FormulaResult);
        return Convert.ToDouble(result);
    }
}

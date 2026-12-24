using DynamicExpresso;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CompileExpression
{
    private readonly Interpreter _interpreter = new();

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.DynamicExpresso)]
    public double DynamicExpresso()
    {
        var compiled = _interpreter.ParseAsDelegate<Func<double>>(ExpressionData.CompileFormula);
        var result = compiled();

        ExpressionChecks.Value(LibraryCatalog.DynamicExpresso, result, ExpressionData.CompileResult);
        return result;
    }
}

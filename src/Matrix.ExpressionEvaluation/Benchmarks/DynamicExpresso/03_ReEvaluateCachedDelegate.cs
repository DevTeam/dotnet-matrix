using DynamicExpresso;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class ReEvaluateCachedDelegate
{
    private readonly Func<double, double, double> _dynamicExpressoCompiled = CreateDynamicExpressoCompiled();

    private static Func<double, double, double> CreateDynamicExpressoCompiled() =>
        new Interpreter().ParseAsDelegate<Func<double, double, double>>(ExpressionData.Formula, "a", "b");

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.DynamicExpresso)]
    public double DynamicExpresso()
    {
        var result = _dynamicExpressoCompiled(ExpressionData.A, ExpressionData.B);

        ExpressionChecks.Value(LibraryCatalog.DynamicExpresso, result, ExpressionData.FormulaResult);
        return result;
    }
}

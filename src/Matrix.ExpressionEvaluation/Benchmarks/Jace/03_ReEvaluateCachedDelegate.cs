using Jace;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class ReEvaluateCachedDelegate
{
    private readonly Func<IDictionary<string, double>, double> _jaceCompiled = CreateJaceCompiled();
    private readonly Dictionary<string, double> _jaceVariables = new()
    {
        ["a"] = ExpressionData.A,
        ["b"] = ExpressionData.B
    };

    private static Func<IDictionary<string, double>, double> CreateJaceCompiled() =>
        new CalculationEngine().Build(ExpressionData.Formula);

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Jace)]
    public double Jace()
    {
        var result = _jaceCompiled(_jaceVariables);

        ExpressionChecks.Value(LibraryCatalog.Jace, result, ExpressionData.FormulaResult);
        return result;
    }
}

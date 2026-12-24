using Jace;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class EvaluateWithParameters
{
    private readonly CalculationEngine _engine = new();
    private readonly Dictionary<string, double> _variables = new()
    {
        ["a"] = ExpressionData.A,
        ["b"] = ExpressionData.B
    };

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Jace)]
    public double Jace()
    {
        var result = _engine.Calculate(ExpressionData.Formula, _variables);

        ExpressionChecks.Value(LibraryCatalog.Jace, result, ExpressionData.FormulaResult);
        return result;
    }
}

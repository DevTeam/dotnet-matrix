using Jace;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class BooleanCondition
{
    private readonly CalculationEngine _engine = new();
    private readonly Dictionary<string, double> _variables = new()
    {
        ["a"] = ExpressionData.A,
        ["b"] = ExpressionData.B
    };

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Jace)]
    public bool Jace()
    {
        var numeric = _engine.Calculate(ExpressionData.ConditionFormula, _variables);
        var result = numeric != 0.0;

        ExpressionChecks.Condition(LibraryCatalog.Jace, result, true);
        return result;
    }
}

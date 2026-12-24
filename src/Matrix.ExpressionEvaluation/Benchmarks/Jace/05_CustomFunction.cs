using Jace;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CustomFunction
{
    private readonly CalculationEngine _jaceEngine = CreateJaceEngine();
    private readonly Dictionary<string, double> _jaceVariables = new()
    {
        ["a"] = ExpressionData.A
    };

    private static CalculationEngine CreateJaceEngine()
    {
        var engine = new CalculationEngine();
        engine.AddFunction("Twice", (Func<double, double>)ExpressionFunctions.Twice, false);
        return engine;
    }

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Jace)]
    public double Jace()
    {
        var result = _jaceEngine.Calculate(ExpressionData.FunctionFormula, _jaceVariables);

        ExpressionChecks.Value(LibraryCatalog.Jace, result, ExpressionData.FunctionResult);
        return result;
    }
}

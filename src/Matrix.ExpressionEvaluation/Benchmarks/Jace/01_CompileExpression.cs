using Jace;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CompileExpression
{
    private static readonly Dictionary<string, double> NoVariables = [];

    private readonly CalculationEngine _engine = new();

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Jace)]
    public double Jace()
    {
        var compiled = _engine.Build(ExpressionData.CompileFormula);
        var result = compiled(NoVariables);

        ExpressionChecks.Value(LibraryCatalog.Jace, result, ExpressionData.CompileResult);
        return result;
    }
}

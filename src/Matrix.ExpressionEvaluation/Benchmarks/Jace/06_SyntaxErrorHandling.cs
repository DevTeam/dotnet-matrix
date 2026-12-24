using Jace;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class SyntaxErrorHandling
{
    private static readonly Dictionary<string, double> NoVariables = [];

    private readonly CalculationEngine _engine = new();

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Jace)]
    public bool Jace()
    {
        string? message;
        try
        {
            _engine.Calculate(ExpressionData.InvalidFormula, NoVariables);
            message = null;
        }
        catch (Exception exception)
        {
            message = exception.Message;
        }

        ExpressionChecks.Error(LibraryCatalog.Jace, message);
        return message is not null;
    }
}

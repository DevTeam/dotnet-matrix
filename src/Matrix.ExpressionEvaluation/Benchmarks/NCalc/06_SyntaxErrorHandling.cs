using NCalc;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class SyntaxErrorHandling
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.NCalc)]
    public bool NCalc()
    {
        string? message;
        try
        {
            var expression = new Expression(ExpressionData.InvalidFormula);
            expression.Evaluate();
            message = null;
        }
        catch (Exception exception)
        {
            message = exception.Message;
        }

        ExpressionChecks.Error(LibraryCatalog.NCalc, message);
        return message is not null;
    }
}

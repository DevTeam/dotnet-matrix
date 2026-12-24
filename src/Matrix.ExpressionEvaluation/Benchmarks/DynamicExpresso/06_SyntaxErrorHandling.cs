using DynamicExpresso;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class SyntaxErrorHandling
{
    private readonly Interpreter _interpreter = new();

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.DynamicExpresso)]
    public bool DynamicExpresso()
    {
        string? message;
        try
        {
            _interpreter.Eval(ExpressionData.InvalidFormula);
            message = null;
        }
        catch (Exception exception)
        {
            message = exception.Message;
        }

        ExpressionChecks.Error(LibraryCatalog.DynamicExpresso, message);
        return message is not null;
    }
}

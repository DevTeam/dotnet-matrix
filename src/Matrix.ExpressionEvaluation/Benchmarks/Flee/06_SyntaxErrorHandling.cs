using System.Globalization;
using Flee.PublicTypes;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class SyntaxErrorHandling
{
    private readonly ExpressionContext _context = new()
    {
        Options = { ParseCulture = CultureInfo.InvariantCulture }
    };

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Flee)]
    public bool Flee()
    {
        string? message;
        try
        {
            var compiled = _context.CompileGeneric<double>(ExpressionData.InvalidFormula);
            compiled.Evaluate();
            message = null;
        }
        catch (Exception exception)
        {
            message = exception.Message;
        }

        ExpressionChecks.Error(LibraryCatalog.Flee, message);
        return message is not null;
    }
}

using System.Globalization;
using Flee.PublicTypes;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CompileExpression
{
    private readonly ExpressionContext _context = new()
    {
        Options = { ParseCulture = CultureInfo.InvariantCulture }
    };

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Flee)]
    public double Flee()
    {
        var compiled = _context.CompileGeneric<double>(ExpressionData.CompileFormula);
        var result = compiled.Evaluate();

        ExpressionChecks.Value(LibraryCatalog.Flee, result, ExpressionData.CompileResult);
        return result;
    }
}

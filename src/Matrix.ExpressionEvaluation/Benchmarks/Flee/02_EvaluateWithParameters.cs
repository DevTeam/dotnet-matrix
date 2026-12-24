using System.Globalization;
using Flee.PublicTypes;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class EvaluateWithParameters
{
    private readonly ExpressionContext _context = new()
    {
        Options = { ParseCulture = CultureInfo.InvariantCulture }
    };

    public EvaluateWithParameters()
    {
        _context.Variables["a"] = ExpressionData.A;
        _context.Variables["b"] = ExpressionData.B;
    }

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Flee)]
    public double Flee()
    {
        var compiled = _context.CompileGeneric<double>(ExpressionData.Formula);
        var result = compiled.Evaluate();

        ExpressionChecks.Value(LibraryCatalog.Flee, result, ExpressionData.FormulaResult);
        return result;
    }
}

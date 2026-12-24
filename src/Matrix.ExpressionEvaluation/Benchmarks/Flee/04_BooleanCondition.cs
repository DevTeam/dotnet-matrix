using System.Globalization;
using Flee.PublicTypes;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class BooleanCondition
{
    private readonly ExpressionContext _context = new()
    {
        Options = { ParseCulture = CultureInfo.InvariantCulture }
    };

    public BooleanCondition()
    {
        _context.Variables["a"] = ExpressionData.A;
        _context.Variables["b"] = ExpressionData.B;
    }

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Flee)]
    public bool Flee()
    {
        var compiled = _context.CompileGeneric<bool>(ExpressionData.ConditionFormula);
        var result = compiled.Evaluate();

        ExpressionChecks.Condition(LibraryCatalog.Flee, result, true);
        return result;
    }
}

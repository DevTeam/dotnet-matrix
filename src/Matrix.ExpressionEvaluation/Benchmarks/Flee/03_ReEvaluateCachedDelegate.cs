using System.Globalization;
using Flee.PublicTypes;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class ReEvaluateCachedDelegate
{
    private readonly IGenericExpression<double> _fleeCompiled = CreateFleeCompiled();

    private static IGenericExpression<double> CreateFleeCompiled()
    {
        var context = new ExpressionContext
        {
            Options = { ParseCulture = CultureInfo.InvariantCulture }
        };
        context.Variables["a"] = ExpressionData.A;
        context.Variables["b"] = ExpressionData.B;
        return context.CompileGeneric<double>(ExpressionData.Formula);
    }

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Flee)]
    public double Flee()
    {
        var result = _fleeCompiled.Evaluate();

        ExpressionChecks.Value(LibraryCatalog.Flee, result, ExpressionData.FormulaResult);
        return result;
    }
}

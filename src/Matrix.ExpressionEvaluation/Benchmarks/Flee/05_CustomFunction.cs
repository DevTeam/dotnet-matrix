using System.Globalization;
using Flee.PublicTypes;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CustomFunction
{
    private readonly ExpressionContext _fleeContext = CreateFleeContext();

    private static ExpressionContext CreateFleeContext()
    {
        var context = new ExpressionContext
        {
            Options = { ParseCulture = CultureInfo.InvariantCulture }
        };
        context.Variables["a"] = ExpressionData.A;
        context.Imports.AddType(typeof(ExpressionFunctions));
        return context;
    }

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Flee)]
    public double Flee()
    {
        var compiled = _fleeContext.CompileGeneric<double>(ExpressionData.FunctionFormula);
        var result = compiled.Evaluate();

        ExpressionChecks.Value(LibraryCatalog.Flee, result, ExpressionData.FunctionResult);
        return result;
    }
}

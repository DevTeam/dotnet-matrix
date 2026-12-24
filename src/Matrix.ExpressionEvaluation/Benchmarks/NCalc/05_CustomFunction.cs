using NCalc;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CustomFunction
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.NCalc)]
    public double NCalc()
    {
        var expression = new Expression(ExpressionData.FunctionFormula);
        expression.Parameters["a"] = ExpressionData.A;
        expression.Functions["Twice"] = args => ExpressionFunctions.Twice(Convert.ToDouble(args.Evaluate(0)));
        var result = Convert.ToDouble(expression.Evaluate());

        ExpressionChecks.Value(LibraryCatalog.NCalc, result, ExpressionData.FunctionResult);
        return result;
    }
}

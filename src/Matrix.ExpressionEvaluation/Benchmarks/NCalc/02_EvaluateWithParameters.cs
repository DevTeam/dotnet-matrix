using NCalc;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class EvaluateWithParameters
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.NCalc)]
    public double NCalc()
    {
        var expression = new Expression(ExpressionData.Formula);
        expression.Parameters["a"] = ExpressionData.A;
        expression.Parameters["b"] = ExpressionData.B;
        var result = Convert.ToDouble(expression.Evaluate());

        ExpressionChecks.Value(LibraryCatalog.NCalc, result, ExpressionData.FormulaResult);
        return result;
    }
}

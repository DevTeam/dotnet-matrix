using NCalc;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class BooleanCondition
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.NCalc)]
    public bool NCalc()
    {
        var expression = new Expression(ExpressionData.ConditionFormula);
        expression.Parameters["a"] = ExpressionData.A;
        expression.Parameters["b"] = ExpressionData.B;
        var result = Convert.ToBoolean(expression.Evaluate());

        ExpressionChecks.Condition(LibraryCatalog.NCalc, result, true);
        return result;
    }
}

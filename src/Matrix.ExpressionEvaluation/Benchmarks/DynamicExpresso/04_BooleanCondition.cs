using DynamicExpresso;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class BooleanCondition
{
    private readonly Interpreter _interpreter = new();

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.DynamicExpresso)]
    public bool DynamicExpresso()
    {
        var result = Convert.ToBoolean(_interpreter.Eval(
            ExpressionData.ConditionFormula,
            new Parameter("a", ExpressionData.A),
            new Parameter("b", ExpressionData.B)));

        ExpressionChecks.Condition(LibraryCatalog.DynamicExpresso, result, true);
        return result;
    }
}

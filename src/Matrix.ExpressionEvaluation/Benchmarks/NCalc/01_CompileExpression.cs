using NCalc;
using NCalc.LambdaCompilation;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CompileExpression
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.NCalc)]
    public double NCalc()
    {
        var expression = new Expression(ExpressionData.CompileFormula);
        var compiled = expression.ToLambda<double>();
        var result = compiled();

        ExpressionChecks.Value(LibraryCatalog.NCalc, result, ExpressionData.CompileResult);
        return result;
    }
}

using NCalc;
using NCalc.LambdaCompilation;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class ReEvaluateCachedDelegate
{
    private readonly Func<ExpressionParameters, double> _ncalcCompiled = CreateNcalcCompiled();
    private readonly ExpressionParameters _ncalcParameters = new()
    {
        a = ExpressionData.A,
        b = ExpressionData.B
    };

    private static Func<ExpressionParameters, double> CreateNcalcCompiled() =>
        new Expression(ExpressionData.Formula).ToLambda<ExpressionParameters, double>();

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.NCalc)]
    public double NCalc()
    {
        var result = _ncalcCompiled(_ncalcParameters);

        ExpressionChecks.Value(LibraryCatalog.NCalc, result, ExpressionData.FormulaResult);
        return result;
    }
}

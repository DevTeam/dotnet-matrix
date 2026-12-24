using DynamicExpresso;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation.Benchmarks;

public partial class CustomFunction
{
    private readonly Interpreter _dynamicExpressoInterpreter = CreateDynamicExpressoInterpreter();

    private static Interpreter CreateDynamicExpressoInterpreter()
    {
        var interpreter = new Interpreter();
        interpreter.SetFunction("Twice", (Func<double, double>)ExpressionFunctions.Twice);
        return interpreter;
    }

    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.DynamicExpresso)]
    public double DynamicExpresso()
    {
        var result = Convert.ToDouble(_dynamicExpressoInterpreter.Eval(
            ExpressionData.FunctionFormula,
            new Parameter("a", ExpressionData.A)));

        ExpressionChecks.Value(LibraryCatalog.DynamicExpresso, result, ExpressionData.FunctionResult);
        return result;
    }
}

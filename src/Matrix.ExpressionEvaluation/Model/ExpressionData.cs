namespace Matrix.ExpressionEvaluation;

/// <summary>
/// The fixed expression texts and parameter values every library receives.
/// See <c>workflows/feature-contracts/expression-evaluation.md</c>.
/// </summary>
public static class ExpressionData
{
    public const string Formula = "(a + b) * 2 - a / 4";

    public const double A = 8.0;

    public const double B = 4.0;

    public const double FormulaResult = 22.0;

    public const string CompileFormula = "(2 + 3) * 4";

    public const double CompileResult = 20.0;

    public const string ConditionFormula = "(a + b) > 10";

    public const string FunctionFormula = "Twice(a)";

    public const double FunctionResult = 16.0;

    public const string InvalidFormula = "1 + * 2";
}

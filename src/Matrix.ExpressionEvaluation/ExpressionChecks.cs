namespace Matrix.ExpressionEvaluation;

/// <summary>
/// Semantic checks for every published result. They run only in the validation
/// variant, so the benchmark assembly carries no assertion machinery on its hot
/// path. See <c>workflows/feature-contracts/expression-evaluation.md</c>.
/// </summary>
internal static class ExpressionChecks
{
    public const double Tolerance = 0.0001;

    [Conditional("MATRIX_VALIDATION")]
    public static void Value(string library, double actual, double expected) =>
        MatrixValidation.Require(
            library,
            Math.Abs(actual - expected) < Tolerance,
            $"Expected {expected}, found {actual}.");

    [Conditional("MATRIX_VALIDATION")]
    public static void Condition(string library, bool actual, bool expected) =>
        MatrixValidation.Require(
            library,
            actual == expected,
            $"Expected {expected}, found {actual}.");

    [Conditional("MATRIX_VALIDATION")]
    public static void Error(string library, string? message) =>
        MatrixValidation.Require(
            library,
            !string.IsNullOrWhiteSpace(message),
            "The invalid expression was rejected without a diagnostic message.");
}

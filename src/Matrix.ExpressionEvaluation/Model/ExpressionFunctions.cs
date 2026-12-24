namespace Matrix.ExpressionEvaluation;

/// <summary>
/// The shared custom function available to every library as <c>Twice</c>.
/// </summary>
public static class ExpressionFunctions
{
    public static double Twice(double value) => value * 2.0;
}

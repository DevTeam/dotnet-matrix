// ReSharper disable InconsistentNaming
namespace Matrix.ExpressionEvaluation;

/// <summary>
/// The parameter context NCalc binds a compiled delegate to. The field names
/// are the identifiers used by the shared expression text.
/// </summary>
public sealed class ExpressionParameters
{
    public double a;

    public double b;
}

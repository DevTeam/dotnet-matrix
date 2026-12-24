using System.Runtime.CompilerServices;
using System.Text;

namespace Matrix.ExcelSpreadsheets;

/// <summary>
/// One-time, process-wide setup the XLSX libraries need before any call:
/// ExcelDataReader and NPOI resolve legacy Windows encodings through
/// <see cref="CodePagesEncodingProvider"/>, which is not registered by default
/// in a .NET application. See <c>workflows/feature-contracts/excel-spreadsheets.md</c>.
/// </summary>
internal static class ExcelBootstrap
{
    private static readonly Lazy<bool> Applied = new(Apply);

    [ModuleInitializer]
    internal static void Initialize() => _ = Applied.Value;

    private static bool Apply()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return true;
    }
}

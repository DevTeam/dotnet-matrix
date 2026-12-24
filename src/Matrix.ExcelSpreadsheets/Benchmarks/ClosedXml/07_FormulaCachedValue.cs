using ClosedXML.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class FormulaCachedValue
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ClosedXml)]
    public double ClosedXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet(ExcelFixture.FormulaSheetName);
        var sum = sheet.Cell("B2").CachedValue.GetNumber() + sheet.Cell("B3").CachedValue.GetNumber();

        ExcelChecks.FormulaSum(LibraryCatalog.ClosedXml, sum);
        return sum;
    }
}

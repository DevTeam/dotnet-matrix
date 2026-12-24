using ClosedXML.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class SheetList
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ClosedXml)]
    public string ClosedXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XLWorkbook(stream);
        var names = string.Join('|', workbook.Worksheets.Select(worksheet => worksheet.Name));

        ExcelChecks.SheetNames(LibraryCatalog.ClosedXml, names);
        return names;
    }
}

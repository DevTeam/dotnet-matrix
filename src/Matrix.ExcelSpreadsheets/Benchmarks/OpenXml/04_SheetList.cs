using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class SheetList
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.OpenXml)]
    public string OpenXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var document = SpreadsheetDocument.Open(stream, false);
        var names = string.Join(
            '|',
            document.WorkbookPart!.Workbook!.Descendants<Sheet>().Select(sheet => sheet.Name!.Value));

        ExcelChecks.SheetNames(LibraryCatalog.OpenXml, names);
        return names;
    }
}

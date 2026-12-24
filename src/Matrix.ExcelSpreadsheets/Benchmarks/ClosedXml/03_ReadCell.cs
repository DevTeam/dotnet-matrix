using ClosedXML.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadCell
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ClosedXml)]
    public int ClosedXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XLWorkbook(stream);
        var cell = workbook.Worksheet(ExcelModel.SheetName).Cell(ExcelFixture.TargetCell);
        var value = cell.GetValue<int>();

        ExcelChecks.Cell(LibraryCatalog.ClosedXml, value);
        return value;
    }
}

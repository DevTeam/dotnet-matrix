using ClosedXML.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamRows
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ClosedXml)]
    public long ClosedXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet(ExcelModel.SheetName);
        long checksum = 0;
        for (var r = 2; r <= ExcelModel.RowCount + 1; r++)
        {
            var row = sheet.Row(r);
            checksum += row.Cell(4).GetValue<int>() + row.Cell(5).GetValue<int>();
        }

        ExcelChecks.StreamRows(LibraryCatalog.ClosedXml, checksum);
        return checksum;
    }
}

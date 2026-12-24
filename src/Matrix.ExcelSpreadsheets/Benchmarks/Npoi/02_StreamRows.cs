using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamRows
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Npoi)]
    public long Npoi()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XSSFWorkbook(stream);
        var sheet = workbook.GetSheet(ExcelModel.SheetName);
        long checksum = 0;
        for (var r = 1; r <= ExcelModel.RowCount; r++)
        {
            var row = sheet.GetRow(r);
            if (row is null)
            {
                continue;
            }

            checksum += (int)row.GetCell(3).NumericCellValue + (int)row.GetCell(4).NumericCellValue;
        }

        ExcelChecks.StreamRows(LibraryCatalog.Npoi, checksum);
        return checksum;
    }
}

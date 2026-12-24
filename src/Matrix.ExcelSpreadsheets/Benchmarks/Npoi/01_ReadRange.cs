using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadRange
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Npoi)]
    public int Npoi()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XSSFWorkbook(stream);
        var sheet = workbook.GetSheet(ExcelModel.SheetName);
        var rows = new List<SheetRow>(ExcelModel.RowCount);
        for (var r = 0; r < ExcelModel.RowCount; r++)
        {
            var row = sheet.GetRow(r + 1);
            rows.Add(new SheetRow
            {
                Id = (int)row.GetCell(0).NumericCellValue,
                Name = row.GetCell(1).StringCellValue,
                Code = row.GetCell(2).StringCellValue,
                Value = (int)row.GetCell(3).NumericCellValue,
                Quantity = (int)row.GetCell(4).NumericCellValue,
                Active = row.GetCell(5).BooleanCellValue,
                Price = (decimal)row.GetCell(6).NumericCellValue,
                Score = row.GetCell(7).NumericCellValue,
                Note = row.GetCell(8).StringCellValue
            });
        }

        ExcelChecks.Rows(LibraryCatalog.Npoi, rows);
        return rows.Count;
    }
}

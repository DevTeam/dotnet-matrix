using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadCell
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Npoi)]
    public int Npoi()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XSSFWorkbook(stream);
        var sheet = workbook.GetSheet(ExcelModel.SheetName);
        var address = new CellReference(ExcelFixture.TargetCell);
        var cell = sheet.GetRow(address.Row).GetCell(address.Col);
        var value = (int)cell.NumericCellValue;

        ExcelChecks.Cell(LibraryCatalog.Npoi, value);
        return value;
    }
}

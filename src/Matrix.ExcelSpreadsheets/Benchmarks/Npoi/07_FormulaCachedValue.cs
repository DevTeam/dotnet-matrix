using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class FormulaCachedValue
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Npoi)]
    public double Npoi()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XSSFWorkbook(stream);
        var sheet = workbook.GetSheet(ExcelFixture.FormulaSheetName);
        var sum = sheet.GetRow(1).GetCell(1).NumericCellValue + sheet.GetRow(2).GetCell(1).NumericCellValue;

        ExcelChecks.FormulaSum(LibraryCatalog.Npoi, sum);
        return sum;
    }
}

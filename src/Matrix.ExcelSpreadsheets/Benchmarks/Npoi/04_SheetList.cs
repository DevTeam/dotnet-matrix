using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class SheetList
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Npoi)]
    public string Npoi()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XSSFWorkbook(stream);
        var names = string.Join('|', Enumerable.Range(0, workbook.NumberOfSheets).Select(workbook.GetSheetName));

        ExcelChecks.SheetNames(LibraryCatalog.Npoi, names);
        return names;
    }
}

using MiniExcelLibs;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadRange
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.MiniExcel)]
    public int MiniExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        var rows = new List<SheetRow>(ExcelModel.RowCount);
        foreach (var row in MiniExcelLibs.MiniExcel.Query<SheetRow>(
                     stream,
                     sheetName: ExcelModel.SheetName,
                     excelType: ExcelType.XLSX,
                     hasHeader: true))
        {
            rows.Add(row);
        }

        ExcelChecks.Rows(LibraryCatalog.MiniExcel, rows);
        return rows.Count;
    }
}

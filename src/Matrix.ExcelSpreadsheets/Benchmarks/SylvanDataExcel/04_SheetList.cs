using Sylvan.Data.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class SheetList
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.SylvanDataExcel)]
    public string SylvanDataExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var reader = Sylvan.Data.Excel.ExcelDataReader.Create(
            stream,
            ExcelWorkbookType.ExcelXml,
            new ExcelDataReaderOptions { Schema = ExcelSchema.Default });
        var names = string.Join('|', reader.WorksheetNames);

        ExcelChecks.SheetNames(LibraryCatalog.SylvanDataExcel, names);
        return names;
    }
}

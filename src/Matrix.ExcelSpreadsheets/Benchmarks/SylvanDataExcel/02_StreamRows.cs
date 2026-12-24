using Sylvan.Data.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamRows
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.SylvanDataExcel)]
    public long SylvanDataExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var reader = Sylvan.Data.Excel.ExcelDataReader.Create(
            stream,
            ExcelWorkbookType.ExcelXml,
            new ExcelDataReaderOptions { Schema = ExcelSchema.Dynamic });
        long checksum = 0;
        while (reader.Read())
        {
            checksum += reader.GetInt32(3) + reader.GetInt32(4);
        }

        ExcelChecks.StreamRows(LibraryCatalog.SylvanDataExcel, checksum);
        return checksum;
    }
}

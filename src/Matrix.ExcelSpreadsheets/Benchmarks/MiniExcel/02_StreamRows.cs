using MiniExcelLibs;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamRows
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.MiniExcel)]
    public long MiniExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        var reader = MiniExcelLibs.MiniExcel.GetReader(
            stream,
            useHeaderRow: true,
            sheetName: ExcelModel.SheetName,
            excelType: ExcelType.XLSX);
        long checksum = 0;
        while (reader.Read())
        {
            checksum += Convert.ToInt32(reader.GetValue(3)) + Convert.ToInt32(reader.GetValue(4));
        }

        reader.Dispose();
        ExcelChecks.StreamRows(LibraryCatalog.MiniExcel, checksum);
        return checksum;
    }
}

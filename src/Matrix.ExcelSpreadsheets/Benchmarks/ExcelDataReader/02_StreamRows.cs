// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamRows
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ExcelDataReader)]
    public long ExcelDataReader()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var reader = global::ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(stream);
        long checksum = 0;
        reader.Read();
        while (reader.Read())
        {
            checksum += Convert.ToInt32(reader.GetValue(3)) + Convert.ToInt32(reader.GetValue(4));
        }

        ExcelChecks.StreamRows(LibraryCatalog.ExcelDataReader, checksum);
        return checksum;
    }
}

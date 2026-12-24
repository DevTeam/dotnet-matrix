// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class SheetList
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ExcelDataReader)]
    public string ExcelDataReader()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var reader = global::ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(stream);
        var names = new List<string>();
        do
        {
            names.Add(reader.Name);
        }
        while (reader.NextResult());

        var result = string.Join('|', names);
        ExcelChecks.SheetNames(LibraryCatalog.ExcelDataReader, result);
        return result;
    }
}

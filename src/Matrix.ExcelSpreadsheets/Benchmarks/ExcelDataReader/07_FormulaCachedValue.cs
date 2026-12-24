// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class FormulaCachedValue
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ExcelDataReader)]
    public double ExcelDataReader()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var reader = global::ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(stream);
        reader.NextResult();
        reader.Read();
        reader.Read();
        var sum = Convert.ToDouble(reader.GetValue(1));
        reader.Read();
        sum += Convert.ToDouble(reader.GetValue(1));

        ExcelChecks.FormulaSum(LibraryCatalog.ExcelDataReader, sum);
        return sum;
    }
}

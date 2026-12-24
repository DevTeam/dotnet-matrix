using Sylvan.Data.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class FormulaCachedValue
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.SylvanDataExcel)]
    public double SylvanDataExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var reader = Sylvan.Data.Excel.ExcelDataReader.Create(
            stream,
            ExcelWorkbookType.ExcelXml,
            new ExcelDataReaderOptions { Schema = ExcelSchema.NoHeaders });
        reader.TryOpenWorksheet(ExcelFixture.FormulaSheetName);
        reader.Read();
        reader.Read();
        var sum = reader.GetDouble(1);
        reader.Read();
        sum += reader.GetDouble(1);

        ExcelChecks.FormulaSum(LibraryCatalog.SylvanDataExcel, sum);
        return sum;
    }
}

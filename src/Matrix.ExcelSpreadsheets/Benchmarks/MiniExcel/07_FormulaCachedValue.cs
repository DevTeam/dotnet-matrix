using MiniExcelLibs;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class FormulaCachedValue
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.MiniExcel)]
    public double MiniExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        var reader = MiniExcelLibs.MiniExcel.GetReader(
            stream,
            useHeaderRow: false,
            sheetName: ExcelFixture.FormulaSheetName,
            excelType: ExcelType.XLSX);
        reader.Read();
        reader.Read();
        var sum = Convert.ToDouble(reader.GetValue(1));
        reader.Read();
        sum += Convert.ToDouble(reader.GetValue(1));
        reader.Dispose();

        ExcelChecks.FormulaSum(LibraryCatalog.MiniExcel, sum);
        return sum;
    }
}

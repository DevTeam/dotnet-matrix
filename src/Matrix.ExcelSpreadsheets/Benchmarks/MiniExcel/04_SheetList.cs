using MiniExcelLibs;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class SheetList
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.MiniExcel)]
    public string MiniExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        var names = string.Join('|', MiniExcelLibs.MiniExcel.GetSheetNames(stream));

        ExcelChecks.SheetNames(LibraryCatalog.MiniExcel, names);
        return names;
    }
}

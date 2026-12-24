using MiniExcelLibs;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamWrite
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.MiniExcel)]
    public byte[] MiniExcel()
    {
        using var output = new MemoryStream();
        MiniExcelLibs.MiniExcel.SaveAs(
            output,
            ExcelModel.Rows,
            printHeader: true,
            sheetName: ExcelModel.SheetName,
            excelType: ExcelType.XLSX);
        var document = output.ToArray();

        ExcelChecks.Written(LibraryCatalog.MiniExcel, document);
        return document;
    }
}

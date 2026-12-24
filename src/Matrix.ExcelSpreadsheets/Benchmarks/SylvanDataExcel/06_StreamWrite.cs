using Sylvan.Data.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamWrite
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.SylvanDataExcel)]
    public byte[] SylvanDataExcel()
    {
        using var output = new MemoryStream();
        using (var writer = ExcelDataWriter.Create(
                   output,
                   ExcelWorkbookType.ExcelXml,
                   new ExcelDataWriterOptions { OwnsStream = false }))
        {
            writer.Write(new ExcelRowDataReader(ExcelModel.Rows), ExcelModel.SheetName);
        }

        var document = output.ToArray();

        ExcelChecks.Written(LibraryCatalog.SylvanDataExcel, document);
        return document;
    }
}

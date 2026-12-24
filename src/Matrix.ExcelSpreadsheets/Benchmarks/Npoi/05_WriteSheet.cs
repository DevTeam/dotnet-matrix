using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class WriteSheet
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.Npoi)]
    public byte[] Npoi()
    {
        using var workbook = new XSSFWorkbook();
        var sheet = workbook.CreateSheet(ExcelModel.SheetName);
        var header = sheet.CreateRow(0);
        for (var c = 0; c < ExcelModel.Headers.Length; c++)
        {
            header.CreateCell(c).SetCellValue(ExcelModel.Headers[c]);
        }

        var rows = ExcelModel.Rows;
        for (var i = 0; i < rows.Length; i++)
        {
            var item = rows[i];
            var row = sheet.CreateRow(i + 1);
            row.CreateCell(0).SetCellValue(item.Id);
            row.CreateCell(1).SetCellValue(item.Name);
            row.CreateCell(2).SetCellValue(item.Code);
            row.CreateCell(3).SetCellValue(item.Value);
            row.CreateCell(4).SetCellValue(item.Quantity);
            row.CreateCell(5).SetCellValue(item.Active);
            row.CreateCell(6).SetCellValue((double)item.Price);
            row.CreateCell(7).SetCellValue(item.Score);
            row.CreateCell(8).SetCellValue(item.Note);
        }

        using var output = new MemoryStream();
        workbook.Write(output, leaveOpen: true);
        var document = output.ToArray();

        ExcelChecks.Written(LibraryCatalog.Npoi, document);
        return document;
    }
}

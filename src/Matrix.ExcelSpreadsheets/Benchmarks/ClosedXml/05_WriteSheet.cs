using ClosedXML.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class WriteSheet
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ClosedXml)]
    public byte[] ClosedXml()
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet(ExcelModel.SheetName);
        for (var c = 0; c < ExcelModel.Headers.Length; c++)
        {
            sheet.Cell(1, c + 1).Value = ExcelModel.Headers[c];
        }

        var rows = ExcelModel.Rows;
        for (var i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            var r = i + 2;
            sheet.Cell(r, 1).Value = row.Id;
            sheet.Cell(r, 2).Value = row.Name;
            sheet.Cell(r, 3).Value = row.Code;
            sheet.Cell(r, 4).Value = row.Value;
            sheet.Cell(r, 5).Value = row.Quantity;
            sheet.Cell(r, 6).Value = row.Active;
            sheet.Cell(r, 7).Value = row.Price;
            sheet.Cell(r, 8).Value = row.Score;
            sheet.Cell(r, 9).Value = row.Note;
        }

        using var output = new MemoryStream();
        workbook.SaveAs(output);
        var document = output.ToArray();

        ExcelChecks.Written(LibraryCatalog.ClosedXml, document);
        return document;
    }
}

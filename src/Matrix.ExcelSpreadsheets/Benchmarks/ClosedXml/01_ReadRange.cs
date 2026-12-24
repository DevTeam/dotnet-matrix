using ClosedXML.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadRange
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.ClosedXml)]
    public int ClosedXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet(ExcelModel.SheetName);
        var rows = new List<SheetRow>(ExcelModel.RowCount);
        for (var r = 2; r <= ExcelModel.RowCount + 1; r++)
        {
            var row = sheet.Row(r);
            rows.Add(new SheetRow
            {
                Id = row.Cell(1).GetValue<int>(),
                Name = row.Cell(2).GetString(),
                Code = row.Cell(3).GetString(),
                Value = row.Cell(4).GetValue<int>(),
                Quantity = row.Cell(5).GetValue<int>(),
                Active = row.Cell(6).GetValue<bool>(),
                Price = (decimal)row.Cell(7).GetValue<double>(),
                Score = row.Cell(8).GetValue<double>(),
                Note = row.Cell(9).GetString()
            });
        }

        ExcelChecks.Rows(LibraryCatalog.ClosedXml, rows);
        return rows.Count;
    }
}

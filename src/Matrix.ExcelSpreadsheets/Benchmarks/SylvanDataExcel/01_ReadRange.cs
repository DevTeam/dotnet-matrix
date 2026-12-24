using Sylvan.Data.Excel;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadRange
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.SylvanDataExcel)]
    public int SylvanDataExcel()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var reader = Sylvan.Data.Excel.ExcelDataReader.Create(
            stream,
            ExcelWorkbookType.ExcelXml,
            new ExcelDataReaderOptions { Schema = ExcelSchema.Dynamic });
        var rows = new List<SheetRow>(ExcelModel.RowCount);
        while (reader.Read())
        {
            rows.Add(new SheetRow
            {
                Id = Convert.ToInt32(reader.GetValue(0)),
                Name = Convert.ToString(reader.GetValue(1)) ?? string.Empty,
                Code = Convert.ToString(reader.GetValue(2)) ?? string.Empty,
                Value = Convert.ToInt32(reader.GetValue(3)),
                Quantity = Convert.ToInt32(reader.GetValue(4)),
                Active = Convert.ToBoolean(reader.GetValue(5)),
                Price = Convert.ToDecimal(reader.GetValue(6)),
                Score = Convert.ToDouble(reader.GetValue(7)),
                Note = Convert.ToString(reader.GetValue(8)) ?? string.Empty
            });
        }

        ExcelChecks.Rows(LibraryCatalog.SylvanDataExcel, rows);
        return rows.Count;
    }
}

using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadRange
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.OpenXml)]
    public int OpenXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var document = SpreadsheetDocument.Open(stream, false);
        var workbookPart = document.WorkbookPart!;
        var sharedStrings = workbookPart.SharedStringTablePart?.SharedStringTable;
        var sheet = workbookPart.Workbook!.Descendants<Sheet>()
            .First(item => item.Name == ExcelModel.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!);
        var rows = new List<SheetRow>(ExcelModel.RowCount);
        var isHeader = true;
        using var reader = OpenXmlReader.Create(worksheetPart);
        while (reader.Read())
        {
            if (reader.ElementType != typeof(Row))
            {
                continue;
            }

            var row = (Row)reader.LoadCurrentElement()!;
            if (isHeader)
            {
                isHeader = false;
                continue;
            }

            var cells = row.Elements<Cell>().ToArray();
            rows.Add(new SheetRow
            {
                Id = (int)ReadNumber(cells[0], sharedStrings),
                Name = ReadText(cells[1], sharedStrings),
                Code = ReadText(cells[2], sharedStrings),
                Value = (int)ReadNumber(cells[3], sharedStrings),
                Quantity = (int)ReadNumber(cells[4], sharedStrings),
                Active = ReadBoolean(cells[5]),
                Price = (decimal)ReadNumber(cells[6], sharedStrings),
                Score = ReadNumber(cells[7], sharedStrings),
                Note = ReadText(cells[8], sharedStrings)
            });
        }

        ExcelChecks.Rows(LibraryCatalog.OpenXml, rows);
        return rows.Count;
    }

    private static string? ReadRaw(Cell cell, SharedStringTable? sharedStrings)
    {
        var value = cell.CellValue?.Text;
        if (value is null)
        {
            return null;
        }

        return cell.DataType?.Value == CellValues.SharedString
            ? sharedStrings!.ElementAt(int.Parse(value, CultureInfo.InvariantCulture)).InnerText
            : value;
    }

    private static string ReadText(Cell cell, SharedStringTable? sharedStrings) =>
        ReadRaw(cell, sharedStrings) ?? string.Empty;

    private static double ReadNumber(Cell cell, SharedStringTable? sharedStrings) =>
        double.Parse(ReadRaw(cell, sharedStrings)!, CultureInfo.InvariantCulture);

    private static bool ReadBoolean(Cell cell) =>
        cell.CellValue?.Text == "1";
}

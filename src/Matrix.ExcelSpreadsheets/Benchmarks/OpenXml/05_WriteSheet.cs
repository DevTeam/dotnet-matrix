using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class WriteSheet
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.OpenXml)]
    public byte[] OpenXml()
    {
        using var output = new MemoryStream();
        using (var document = SpreadsheetDocument.Create(output, SpreadsheetDocumentType.Workbook))
        {
            var workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData();
            sheetData.Append(HeaderRow());
            var rows = ExcelModel.Rows;
            for (var i = 0; i < rows.Length; i++)
            {
                sheetData.Append(DataRow((uint)(i + 2), rows[i]));
            }

            worksheetPart.Worksheet = new Worksheet(sheetData);
            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = ExcelModel.SheetName
            });
        }

        var documentBytes = output.ToArray();

        ExcelChecks.Written(LibraryCatalog.OpenXml, documentBytes);
        return documentBytes;
    }

    private static Row HeaderRow()
    {
        var cells = new OpenXmlElement[ExcelModel.Headers.Length];
        for (var i = 0; i < cells.Length; i++)
        {
            cells[i] = InlineText(1, i + 1, ExcelModel.Headers[i]);
        }

        return new Row(cells);
    }

    private static Row DataRow(uint row, SheetRow item) =>
        new(
            Number(row, 1, item.Id),
            InlineText(row, 2, item.Name),
            InlineText(row, 3, item.Code),
            Number(row, 4, item.Value),
            Number(row, 5, item.Quantity),
            new Cell
            {
                CellReference = $"{Column(6)}{row.ToString(CultureInfo.InvariantCulture)}",
                DataType = CellValues.Boolean,
                CellValue = new CellValue(item.Active ? "1" : "0")
            },
            Number(row, 7, (double)item.Price),
            Number(row, 8, item.Score),
            InlineText(row, 9, item.Note));

    private static string Column(int index) => ((char)('A' + index - 1)).ToString();

    private static Cell Number(uint row, int column, double value) =>
        new()
        {
            CellReference = $"{Column(column)}{row.ToString(CultureInfo.InvariantCulture)}",
            DataType = CellValues.Number,
            CellValue = new CellValue(value.ToString(CultureInfo.InvariantCulture))
        };

    private static Cell Number(uint row, int column, int value) =>
        new()
        {
            CellReference = $"{Column(column)}{row.ToString(CultureInfo.InvariantCulture)}",
            DataType = CellValues.Number,
            CellValue = new CellValue(value.ToString(CultureInfo.InvariantCulture))
        };

    private static Cell InlineText(uint row, int column, string value) =>
        new()
        {
            CellReference = $"{Column(column)}{row.ToString(CultureInfo.InvariantCulture)}",
            DataType = CellValues.InlineString,
            InlineString = new InlineString(new Text(value))
        };
}

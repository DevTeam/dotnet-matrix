using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamWrite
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
            using (var writer = OpenXmlWriter.Create(worksheetPart))
            {
                writer.WriteStartElement(new Worksheet());
                writer.WriteStartElement(new SheetData());
                writer.WriteStartElement(new Row());
                for (var c = 0; c < ExcelModel.Headers.Length; c++)
                {
                    writer.WriteElement(InlineText(1, c + 1, ExcelModel.Headers[c]));
                }

                writer.WriteEndElement();

                var rows = ExcelModel.Rows;
                for (var i = 0; i < rows.Length; i++)
                {
                    var item = rows[i];
                    var rowIndex = (uint)(i + 2);
                    writer.WriteStartElement(new Row());
                    writer.WriteElement(Number(rowIndex, 1, item.Id));
                    writer.WriteElement(InlineText(rowIndex, 2, item.Name));
                    writer.WriteElement(InlineText(rowIndex, 3, item.Code));
                    writer.WriteElement(Number(rowIndex, 4, item.Value));
                    writer.WriteElement(Number(rowIndex, 5, item.Quantity));
                    writer.WriteElement(new Cell
                    {
                        CellReference = $"{Column(6)}{rowIndex.ToString(CultureInfo.InvariantCulture)}",
                        DataType = CellValues.Boolean,
                        CellValue = new CellValue(item.Active ? "1" : "0")
                    });
                    writer.WriteElement(Number(rowIndex, 7, (double)item.Price));
                    writer.WriteElement(Number(rowIndex, 8, item.Score));
                    writer.WriteElement(InlineText(rowIndex, 9, item.Note));
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                writer.WriteEndElement();
            }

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

    private static string Column(int index) => ((char)('A' + index - 1)).ToString();

    private static Cell Number(uint row, int column, int value) =>
        new()
        {
            CellReference = $"{Column(column)}{row.ToString(CultureInfo.InvariantCulture)}",
            DataType = CellValues.Number,
            CellValue = new CellValue(value.ToString(CultureInfo.InvariantCulture))
        };

    private static Cell Number(uint row, int column, double value) =>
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

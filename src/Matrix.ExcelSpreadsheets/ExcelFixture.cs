using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Matrix.ExcelSpreadsheets;

/// <summary>
/// The single deterministic reading fixture every reader receives. It is built
/// once with the Open XML SDK, because only an explicit writer stores both the
/// formula text and its cached value in a formula cell.
/// See <c>workflows/feature-contracts/excel-spreadsheets.md</c>.
/// </summary>
public static class ExcelFixture
{
    public const string FormulaSheetName = "Formulas";

    public const string SummarySheetName = "Summary";

    public const string SheetNames = "Data|Formulas|Summary";

    public const string TargetCell = "D502";

    public const int TargetCellValue = 3507;

    public const double FormulaCachedSum = 230;

    private static readonly Lazy<byte[]> Value = new(Create);

    public static byte[] Bytes => Value.Value;

    private static byte[] Create()
    {
        using var stream = new MemoryStream();
        using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
        {
            var workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            workbookPart.Workbook.AppendChild(new Sheets());
            var sharedStrings = new SharedStringTable();
            workbookPart.AddNewPart<SharedStringTablePart>().SharedStringTable = sharedStrings;
            var index = new Dictionary<string, int>(StringComparer.Ordinal);

            var dataPart = AddSheet(workbookPart, 1, ExcelModel.SheetName);
            var dataRows = new List<OpenXmlElement>(ExcelModel.RowCount + 1) { HeaderRow(sharedStrings, index) };
            for (var number = 1; number <= ExcelModel.RowCount; number++)
            {
                var item = ExcelModel.Row(number);
                var rowIndex = (uint)(number + 1);
                dataRows.Add(new Row(
                    Text(rowIndex, 1, item.Id.ToString(CultureInfo.InvariantCulture)),
                    Shared(rowIndex, 2, item.Name, sharedStrings, index),
                    Shared(rowIndex, 3, item.Code, sharedStrings, index),
                    Text(rowIndex, 4, item.Value.ToString(CultureInfo.InvariantCulture)),
                    Text(rowIndex, 5, item.Quantity.ToString(CultureInfo.InvariantCulture)),
                    Boolean(rowIndex, 6, item.Active),
                    Text(rowIndex, 7, item.Price.ToString(CultureInfo.InvariantCulture)),
                    Text(rowIndex, 8, item.Score.ToString(CultureInfo.InvariantCulture)),
                    Shared(rowIndex, 9, item.Note, sharedStrings, index)));
            }

            dataPart.Worksheet = new Worksheet(new SheetData(dataRows));

            var formulaPart = AddSheet(workbookPart, 2, FormulaSheetName);
            formulaPart.Worksheet = new Worksheet(new SheetData(
                new Row(
                    Shared(1, 1, "a", sharedStrings, index),
                    Text(1, 2, "10"),
                    Text(1, 3, "20")),
                new Row(
                    Shared(2, 1, "sum", sharedStrings, index),
                    Formula(2, 2, "B1+C1", "30")),
                new Row(
                    Formula(3, 2, "B1*C1", "200"))));

            var summaryPart = AddSheet(workbookPart, 3, SummarySheetName);
            summaryPart.Worksheet = new Worksheet(new SheetData(
                new Row(Shared(1, 1, "Summary", sharedStrings, index)),
                new Row(Shared(2, 1, "Generated for dotnet-matrix", sharedStrings, index)),
                new Row(Shared(3, 1, "Deterministic fixture", sharedStrings, index))));
        }

        return stream.ToArray();
    }

    private static WorksheetPart AddSheet(WorkbookPart workbookPart, uint sheetId, string name)
    {
        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        var sheets = workbookPart.Workbook!.GetFirstChild<Sheets>()!;
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = sheetId,
            Name = name
        });
        return worksheetPart;
    }

    private static Row HeaderRow(SharedStringTable sharedStrings, Dictionary<string, int> index)
    {
        var cells = new OpenXmlElement[ExcelModel.Headers.Length];
        for (var column = 0; column < cells.Length; column++)
        {
            cells[column] = Shared(1, column + 1, ExcelModel.Headers[column], sharedStrings, index);
        }

        return new Row(cells);
    }

    private static string Reference(uint row, int column) =>
        $"{(char)('A' + column - 1)}{row.ToString(CultureInfo.InvariantCulture)}";

    private static Cell Text(uint row, int column, string value) =>
        new()
        {
            CellReference = Reference(row, column),
            DataType = CellValues.Number,
            CellValue = new CellValue(value)
        };

    private static Cell Boolean(uint row, int column, bool value) =>
        new()
        {
            CellReference = Reference(row, column),
            DataType = CellValues.Boolean,
            CellValue = new CellValue(value ? "1" : "0")
        };

    private static Cell Formula(uint row, int column, string formula, string cached) =>
        new()
        {
            CellReference = Reference(row, column),
            CellFormula = new CellFormula(formula),
            CellValue = new CellValue(cached)
        };

    private static Cell Shared(
        uint row,
        int column,
        string value,
        SharedStringTable table,
        Dictionary<string, int> index)
    {
        if (!index.TryGetValue(value, out var position))
        {
            position = index.Count;
            index.Add(value, position);
            table.AppendChild(new SharedStringItem(new Text(value)));
        }

        return new Cell
        {
            CellReference = Reference(row, column),
            DataType = CellValues.SharedString,
            CellValue = new CellValue(position.ToString(CultureInfo.InvariantCulture))
        };
    }
}

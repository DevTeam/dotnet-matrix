using System.Globalization;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class ReadCell
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.OpenXml)]
    public int OpenXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var document = SpreadsheetDocument.Open(stream, false);
        var workbookPart = document.WorkbookPart!;
        var sheet = workbookPart.Workbook!.Descendants<Sheet>()
            .First(item => item.Name == ExcelModel.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!);
        var cell = worksheetPart.Worksheet!.Descendants<Cell>()
            .FirstOrDefault(item => item.CellReference == ExcelFixture.TargetCell);
        var value = (int)double.Parse(cell!.CellValue!.Text, CultureInfo.InvariantCulture);

        ExcelChecks.Cell(LibraryCatalog.OpenXml, value);
        return value;
    }
}

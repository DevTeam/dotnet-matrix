using System.Globalization;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class FormulaCachedValue
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.OpenXml)]
    public double OpenXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var document = SpreadsheetDocument.Open(stream, false);
        var workbookPart = document.WorkbookPart!;
        var sheet = workbookPart.Workbook!.Descendants<Sheet>()
            .First(item => item.Name == ExcelFixture.FormulaSheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!);
        var cells = worksheetPart.Worksheet!.Descendants<Cell>()
            .ToDictionary(cell => cell.CellReference!.Value!, cell => cell);
        var sum = double.Parse(cells["B2"].CellValue!.Text, CultureInfo.InvariantCulture)
                  + double.Parse(cells["B3"].CellValue!.Text, CultureInfo.InvariantCulture);

        ExcelChecks.FormulaSum(LibraryCatalog.OpenXml, sum);
        return sum;
    }
}

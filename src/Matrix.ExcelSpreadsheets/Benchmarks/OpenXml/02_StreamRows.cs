using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
namespace Matrix.ExcelSpreadsheets.Benchmarks;

public partial class StreamRows
{
    [Benchmark]
    [LibraryBenchmark(LibraryCatalog.OpenXml)]
    public long OpenXml()
    {
        using var stream = new MemoryStream(ExcelFixture.Bytes, false);
        using var document = SpreadsheetDocument.Open(stream, false);
        var workbookPart = document.WorkbookPart!;
        var sheet = workbookPart.Workbook!.Descendants<Sheet>()
            .First(item => item.Name == ExcelModel.SheetName);
        var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!);
        long checksum = 0;
        var isHeader = true;
        using var reader = OpenXmlReader.Create(worksheetPart);
        while (reader.Read())
        {
            if (!reader.IsStartElement || reader.ElementType != typeof(Row))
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
            checksum += (int)double.Parse(cells[3].CellValue!.Text, CultureInfo.InvariantCulture)
                        + (int)double.Parse(cells[4].CellValue!.Text, CultureInfo.InvariantCulture);
        }

        ExcelChecks.StreamRows(LibraryCatalog.OpenXml, checksum);
        return checksum;
    }
}

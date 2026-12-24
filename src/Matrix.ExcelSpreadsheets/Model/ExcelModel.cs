namespace Matrix.ExcelSpreadsheets;

/// <summary>
/// The shared description of the sheet every writer produces and every reader
/// receives. The fixture writer and the writing scenarios build the same rows
/// from this model, so reading and writing results stay comparable.
/// See <c>workflows/feature-contracts/excel-spreadsheets.md</c>.
/// </summary>
public static class ExcelModel
{
    public const string SheetName = "Data";

    public const int RowCount = 1000;

    public const int HeaderRow = 1;

    public static readonly string[] Headers =
        ["Id", "Name", "Code", "Value", "Quantity", "Active", "Price", "Score", "Note"];

    private static readonly SheetRow[] RowsValue = CreateRows();

    public static SheetRow[] Rows => RowsValue;

    public static SheetRow Row(int number) => new()
    {
        Id = number,
        Name = $"name-{number - 1:D4}",
        Code = $"C{number - 1:D4}",
        Value = number * 7,
        Quantity = ((number - 1) % 10) + 1,
        Active = number % 2 == 1,
        Price = 10.25m + ((number - 1) * 0.5m),
        Score = (number - 1) * 1.5,
        Note = $"note-{number - 1:D4}"
    };

    private static SheetRow[] CreateRows()
    {
        var rows = new SheetRow[RowCount];
        for (var i = 0; i < RowCount; i++)
        {
            rows[i] = Row(i + 1);
        }

        return rows;
    }
}

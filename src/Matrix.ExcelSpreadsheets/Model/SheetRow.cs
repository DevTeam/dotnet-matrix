namespace Matrix.ExcelSpreadsheets;

/// <summary>
/// One typed row of the shared `Data` sheet. A mutable class because library
/// adapters may materialize it through their own object mapping.
/// See <c>workflows/feature-contracts/excel-spreadsheets.md</c>.
/// </summary>
public sealed class SheetRow
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public int Value { get; set; }

    public int Quantity { get; set; }

    public bool Active { get; set; }

    public decimal Price { get; set; }

    public double Score { get; set; }

    public string Note { get; set; } = string.Empty;

    public override string ToString() =>
        $"{Id}|{Name}|{Code}|{Value}|{Quantity}|{Active}|{Price}|{Score}|{Note}";
}

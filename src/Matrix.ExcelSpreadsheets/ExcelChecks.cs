using System.Globalization;
using ExcelDataReader;

namespace Matrix.ExcelSpreadsheets;

/// <summary>
/// Semantic checks for every published result. They run only in the validation
/// variant, so the benchmark assembly carries no assertion machinery on its hot
/// path. See <c>workflows/feature-contracts/excel-spreadsheets.md</c>.
/// </summary>
internal static class ExcelChecks
{
    [Conditional("MATRIX_VALIDATION")]
    public static void Rows(string library, IReadOnlyList<SheetRow> rows)
    {
        MatrixValidation.Require(library, rows.Count == ExcelModel.RowCount, $"Expected {ExcelModel.RowCount} data rows, found {rows.Count}.");
        RequireSame(library, "first", rows[0], ExcelModel.Row(1));
        RequireSame(library, "last", rows[^1], ExcelModel.Row(ExcelModel.RowCount));
    }

    [Conditional("MATRIX_VALIDATION")]
    public static void StreamRows(string library, long checksum) =>
        MatrixValidation.Require(
            library,
            checksum == ExpectedChecksum(),
            $"Expected checksum {ExpectedChecksum()}, found {checksum}.");

    [Conditional("MATRIX_VALIDATION")]
    public static void Cell(string library, int actual) =>
        MatrixValidation.Require(
            library,
            actual == ExcelFixture.TargetCellValue,
            $"Expected {ExcelFixture.TargetCellValue} in {ExcelFixture.TargetCell}, found {actual}.");

    [Conditional("MATRIX_VALIDATION")]
    public static void SheetNames(string library, string actual) =>
        MatrixValidation.Require(
            library,
            string.Equals(actual, ExcelFixture.SheetNames, StringComparison.Ordinal),
            $"Expected sheet names '{ExcelFixture.SheetNames}', found '{actual}'.");

    [Conditional("MATRIX_VALIDATION")]
    public static void FormulaSum(string library, double actual) =>
        MatrixValidation.Require(
            library,
            Math.Abs(actual - ExcelFixture.FormulaCachedSum) < 0.0001,
            $"Expected cached formula sum {ExcelFixture.FormulaCachedSum}, found {actual}.");

    /// <summary>
    /// Every written workbook is read back with ExcelDataReader, an independent
    /// participant, so a workbook that dropped rows or values fails here.
    /// </summary>
    [Conditional("MATRIX_VALIDATION")]
    public static void Written(string library, byte[] document)
    {
        MatrixValidation.Require(library, document.Length > 0, "The writer produced no bytes.");
        using var stream = new MemoryStream(document, false);
        using var reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        MatrixValidation.Require(library, reader.Read(), "The written workbook has no header row.");
        for (var column = 0; column < ExcelModel.Headers.Length; column++)
        {
            var actual = Convert.ToString(reader.GetValue(column), CultureInfo.InvariantCulture);
            MatrixValidation.Require(
                library,
                string.Equals(actual, ExcelModel.Headers[column], StringComparison.Ordinal),
                $"Header column {column + 1} is '{actual}', expected '{ExcelModel.Headers[column]}'.");
        }

        var count = 0;
        SheetRow? first = null;
        SheetRow? last = null;
        while (reader.Read())
        {
            count++;
            var row = ReadRow(reader);
            first ??= row;
            last = row;
        }

        MatrixValidation.Require(library, count == ExcelModel.RowCount, $"Expected {ExcelModel.RowCount} data rows, found {count}.");
        MatrixValidation.Require(library, first is not null && last is not null, "The written workbook has no data rows.");
        RequireSame(library, "first", first!, ExcelModel.Row(1));
        RequireSame(library, "last", last!, ExcelModel.Row(ExcelModel.RowCount));
    }

    private static SheetRow ReadRow(IExcelDataReader reader) => new()
    {
        Id = Convert.ToInt32(reader.GetValue(0), CultureInfo.InvariantCulture),
        Name = Convert.ToString(reader.GetValue(1), CultureInfo.InvariantCulture) ?? string.Empty,
        Code = Convert.ToString(reader.GetValue(2), CultureInfo.InvariantCulture) ?? string.Empty,
        Value = Convert.ToInt32(reader.GetValue(3), CultureInfo.InvariantCulture),
        Quantity = Convert.ToInt32(reader.GetValue(4), CultureInfo.InvariantCulture),
        Active = Convert.ToBoolean(reader.GetValue(5), CultureInfo.InvariantCulture),
        Price = Convert.ToDecimal(reader.GetValue(6), CultureInfo.InvariantCulture),
        Score = Convert.ToDouble(reader.GetValue(7), CultureInfo.InvariantCulture),
        Note = Convert.ToString(reader.GetValue(8), CultureInfo.InvariantCulture) ?? string.Empty
    };

    private static void RequireSame(string library, string label, SheetRow actual, SheetRow expected)
    {
        MatrixValidation.Require(library, actual.Id == expected.Id, $"{label} row Id is {actual.Id}, expected {expected.Id}.");
        MatrixValidation.Require(library, string.Equals(actual.Name, expected.Name, StringComparison.Ordinal), $"{label} row Name is '{actual.Name}', expected '{expected.Name}'.");
        MatrixValidation.Require(library, string.Equals(actual.Code, expected.Code, StringComparison.Ordinal), $"{label} row Code is '{actual.Code}', expected '{expected.Code}'.");
        MatrixValidation.Require(library, actual.Value == expected.Value, $"{label} row Value is {actual.Value}, expected {expected.Value}.");
        MatrixValidation.Require(library, actual.Quantity == expected.Quantity, $"{label} row Quantity is {actual.Quantity}, expected {expected.Quantity}.");
        MatrixValidation.Require(library, actual.Active == expected.Active, $"{label} row Active is {actual.Active}, expected {expected.Active}.");
        MatrixValidation.Require(library, actual.Price == expected.Price, $"{label} row Price is {actual.Price}, expected {expected.Price}.");
        MatrixValidation.Require(library, actual.Score == expected.Score, $"{label} row Score is {actual.Score}, expected {expected.Score}.");
        MatrixValidation.Require(library, string.Equals(actual.Note, expected.Note, StringComparison.Ordinal), $"{label} row Note is '{actual.Note}', expected '{expected.Note}'.");
    }

    private static long ExpectedChecksum()
    {
        long checksum = 0;
        foreach (var row in ExcelModel.Rows)
        {
            checksum += row.Value + row.Quantity;
        }

        return checksum;
    }
}

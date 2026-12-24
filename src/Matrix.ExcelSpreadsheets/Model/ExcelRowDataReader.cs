using System.Collections;
using System.Data.Common;

namespace Matrix.ExcelSpreadsheets;

/// <summary>
/// The typed <see cref="DbDataReader"/> over the shared writing model. The
/// forward-only writer of Sylvan.Data.Excel consumes a data reader; supplying
/// one keeps the measured work equivalent to the other libraries' writers: build
/// the workbook from the model rows.
/// </summary>
public sealed class ExcelRowDataReader : DbDataReader
{
    private static readonly string[] Names = ExcelModel.Headers;

    private static readonly Type[] Types =
        [typeof(int), typeof(string), typeof(string), typeof(int), typeof(int), typeof(bool), typeof(decimal), typeof(double), typeof(string)];

    private readonly IReadOnlyList<SheetRow> _rows;

    private int _index = -1;

    public ExcelRowDataReader(IReadOnlyList<SheetRow> rows)
    {
        _rows = rows;
    }

    public override int FieldCount => Names.Length;

    public override bool HasRows => _rows.Count > 0;

    public override bool IsClosed => false;

    public override int RecordsAffected => -1;

    public override int Depth => 0;

    public override object this[int ordinal] => GetValue(ordinal);

    public override object this[string name] => GetValue(GetOrdinal(name));

    public override string GetName(int ordinal) => Names[ordinal];

    public override Type GetFieldType(int ordinal) => Types[ordinal];

    public override string GetDataTypeName(int ordinal) => Types[ordinal].Name;

    public override int GetOrdinal(string name)
    {
        for (var i = 0; i < Names.Length; i++)
        {
            if (string.Equals(Names[i], name, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        throw new IndexOutOfRangeException($"Unknown column '{name}'.");
    }

    public override bool Read()
    {
        _index++;
        return _index < _rows.Count;
    }

    public override bool NextResult() => false;

    public override IEnumerator GetEnumerator() => new DbEnumerator(this);

    public override bool IsDBNull(int ordinal) => false;

    public override object GetValue(int ordinal)
    {
        var row = _rows[_index];
        return ordinal switch
        {
            0 => row.Id,
            1 => row.Name,
            2 => row.Code,
            3 => row.Value,
            4 => row.Quantity,
            5 => row.Active,
            6 => row.Price,
            7 => row.Score,
            _ => row.Note
        };
    }

    public override int GetValues(object[] values)
    {
        var count = Math.Min(values.Length, Names.Length);
        for (var i = 0; i < count; i++)
        {
            values[i] = GetValue(i);
        }

        return count;
    }

    public override bool GetBoolean(int ordinal) => _rows[_index].Active;

    public override byte GetByte(int ordinal) => throw new NotSupportedException();

    public override long GetBytes(int ordinal, long dataOffset, byte[]? buffer, int bufferOffset, int length) => throw new NotSupportedException();

    public override char GetChar(int ordinal) => throw new NotSupportedException();

    public override long GetChars(int ordinal, long dataOffset, char[]? buffer, int bufferOffset, int length) => throw new NotSupportedException();

    public override DateTime GetDateTime(int ordinal) => throw new NotSupportedException();

    public override decimal GetDecimal(int ordinal) => Convert.ToDecimal(GetValue(ordinal));

    public override double GetDouble(int ordinal) => Convert.ToDouble(GetValue(ordinal));

    public override float GetFloat(int ordinal) => Convert.ToSingle(GetValue(ordinal));

    public override Guid GetGuid(int ordinal) => throw new NotSupportedException();

    public override short GetInt16(int ordinal) => Convert.ToInt16(GetValue(ordinal));

    public override int GetInt32(int ordinal) => Convert.ToInt32(GetValue(ordinal));

    public override long GetInt64(int ordinal) => Convert.ToInt64(GetValue(ordinal));

    public override string GetString(int ordinal) => Convert.ToString(GetValue(ordinal)) ?? string.Empty;
}

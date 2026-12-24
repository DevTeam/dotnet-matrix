namespace Matrix.ExcelSpreadsheets;

/// <summary>
/// Materializes the shared fixture and the writing model once per benchmark
/// class, so the first invocation of a measured method never pays for fixture
/// generation. The contract requires setup outside measurement.
/// </summary>
public abstract class ExcelBenchmarkBase
{
    [GlobalSetup]
    public void PrepareExcelInputs()
    {
        _ = ExcelFixture.Bytes;
        _ = ExcelModel.Rows;
    }
}

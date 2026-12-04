namespace AtataSamples.CsvDataSource;

[CsvRecord]
public sealed partial record class AdditionModel
{
    public int Value1 { get; set; }

    public int Value2 { get; set; }

    public override string ToString() =>
        TestParametersFormatter.Format(this);
}

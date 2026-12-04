namespace AtataSamples.CsvDataSource;

public sealed class CalculationTests : AtataTestSuite
{
    public static IEnumerable<TestCaseData> AdditionModels =>
        CsvSource.Get<AdditionModel, int>("addition-models.csv");

    [TestCaseSource(nameof(AdditionModels))]
    public int Addition(AdditionModel model) =>
        Go.To<CalculationsPage>()
            .AdditionValue1.Set(model.Value1)
            .AdditionValue2.Set(model.Value2)
            .AdditionResult.Value;
}

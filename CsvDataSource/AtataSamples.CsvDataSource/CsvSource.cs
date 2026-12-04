namespace AtataSamples.CsvDataSource;

public static class CsvSource
{
    public static TestCaseData[] Get<T>(string filePath)
    {
        string completeFilePath = Path.IsPathRooted(filePath)
            ? filePath
            : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);

        using StreamReader streamReader = new(completeFilePath);
        using CsvReader csvReader = CsvReader.Create(streamReader);

        return [.. csvReader.GetRecords<T>().Select(x => new TestCaseData(x))];
    }

    public static TestCaseData[] Get<T, TExpectedResult>(string filePath, string expectedResultName = "ExpectedResult")
        where TExpectedResult : ISpanParsable<TExpectedResult>
    {
        string completeFilePath = Path.IsPathRooted(filePath)
            ? filePath
            : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);

        using StreamReader streamReader = new(completeFilePath);

        TestCaseData[] dataItems;

        using (CsvReader csvReader = CsvReader.Create(streamReader, leaveOpen: true))
        {
            dataItems = [.. csvReader.GetRecords<T>().Select(x => new TestCaseData(x))];
        }

        // Reset stream reader to beginning.
        streamReader.BaseStream.Position = 0;

        using CsvReader csvReaderOfResults = CsvReader.Create(streamReader);

        //// Read the header line.
        csvReaderOfResults.ReadHeader();

        TExpectedResult[] expectedResults = [.. GetExpectedResults<TExpectedResult>(csvReaderOfResults, expectedResultName)];

        for (int i = 0; i < dataItems.Length; i++)
        {
            dataItems[i].Returns(expectedResults[i]);
        }

        return dataItems;
    }

    private static IEnumerable<TExpectedResult> GetExpectedResults<TExpectedResult>(CsvReader csvReader, string expectedResultName)
        where TExpectedResult : ISpanParsable<TExpectedResult>
    {
        while (csvReader.Read())
        {
            yield return csvReader.Parse<TExpectedResult>(expectedResultName);
        }
    }
}

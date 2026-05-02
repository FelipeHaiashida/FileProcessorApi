using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace FileProcessorApi.Services.Parsers;

public class CsvFileParser : IFileParser
{
    public async Task<List<Dictionary<string, string>>> ParseAsync(Stream fileStream)
    {
        var results = new List<Dictionary<string, string>>();
        using var reader = new StreamReader(fileStream);
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            MissingFieldFound = null,
            BadDataFound = null
        };
        using var csv = new CsvReader(reader, config);

        await csv.ReadAsync();
        csv.ReadHeader();
        var headers = csv.HeaderRecord ?? Array.Empty<string>();

        while (await csv.ReadAsync())
        {
            var row = new Dictionary<string, string>();
            foreach (var header in headers)
                row[header] = csv.GetField(header) ?? string.Empty;
            results.Add(row);
        }

        return results;
    }
}

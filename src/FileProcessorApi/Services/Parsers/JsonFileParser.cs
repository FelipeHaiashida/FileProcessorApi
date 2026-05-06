using System.Text.Json;

namespace FileProcessorApi.Services.Parsers;

public class JsonFileParser : IFileParser
{
    public async Task<List<Dictionary<string, string>>> ParseAsync(Stream fileStream)
    {
        var results = new List<Dictionary<string, string>>();
        using var doc = await JsonDocument.ParseAsync(fileStream);

        var elements = doc.RootElement.ValueKind == JsonValueKind.Array
            ? doc.RootElement.EnumerateArray().ToList()
            : new List<JsonElement> { doc.RootElement };

        foreach (var element in elements)
        {
            var row = new Dictionary<string, string>();
            foreach (var property in element.EnumerateObject())
                row[property.Name] = property.Value.ToString();
            results.Add(row);
        }

        return results;
    }
}

namespace FileProcessorApi.Services.Parsers;

public interface IFileParser
{
    Task<List<Dictionary<string, string>>> ParseAsync(Stream fileStream);
}

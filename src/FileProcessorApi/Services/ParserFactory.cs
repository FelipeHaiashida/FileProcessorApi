using FileProcessorApi.Models;
using FileProcessorApi.Services.Parsers;

namespace FileProcessorApi.Services;

public class ParserFactory
{
    private readonly CsvFileParser _csv;
    private readonly JsonFileParser _json;
    private readonly ExcelFileParser _excel;

    public ParserFactory(CsvFileParser csv, JsonFileParser json, ExcelFileParser excel)
    {
        _csv = csv;
        _json = json;
        _excel = excel;
    }

    public IFileParser GetParser(FileType fileType) => fileType switch
    {
        FileType.Csv => _csv,
        FileType.Json => _json,
        FileType.Excel => _excel,
        _ => throw new ArgumentOutOfRangeException(nameof(fileType))
    };
}

using ClosedXML.Excel;

namespace FileProcessorApi.Services.Parsers;

public class ExcelFileParser : IFileParser
{
    public Task<List<Dictionary<string, string>>> ParseAsync(Stream fileStream)
    {
        var results = new List<Dictionary<string, string>>();
        using var workbook = new XLWorkbook(fileStream);
        var worksheet = workbook.Worksheets.First();
        var rows = worksheet.RangeUsed()?.RowsUsed().ToList();

        if (rows == null || rows.Count < 2)
            return Task.FromResult(results);

        var headers = rows[0].Cells().Select(c => c.GetString()).ToList();

        foreach (var row in rows.Skip(1))
        {
            var cells = row.Cells().ToList();
            var dict = new Dictionary<string, string>();
            for (int i = 0; i < headers.Count; i++)
                dict[headers[i]] = i < cells.Count ? cells[i].GetString() : string.Empty;
            results.Add(dict);
        }

        return Task.FromResult(results);
    }
}

using System.Text.Json;

namespace FileProcessorApi.DTOs;

public class DataRecordDto
{
    public int Id { get; set; }
    public int UploadedFileId { get; set; }
    public int RowIndex { get; set; }
    public Dictionary<string, string>? Data { get; set; }
    public DateTime ProcessedAt { get; set; }

    public static DataRecordDto From(Models.DataRecord record) => new()
    {
        Id = record.Id,
        UploadedFileId = record.UploadedFileId,
        RowIndex = record.RowIndex,
        Data = JsonSerializer.Deserialize<Dictionary<string, string>>(record.Data),
        ProcessedAt = record.ProcessedAt
    };
}

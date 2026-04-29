namespace FileProcessorApi.Models;

public class DataRecord
{
    public int Id { get; set; }
    public int UploadedFileId { get; set; }
    public int RowIndex { get; set; }
    public string Data { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
    public UploadedFile UploadedFile { get; set; } = null!;
}

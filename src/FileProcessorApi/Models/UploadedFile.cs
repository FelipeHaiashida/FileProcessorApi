namespace FileProcessorApi.Models;

public class UploadedFile
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public FileType FileType { get; set; }
    public DateTime UploadedAt { get; set; }
    public FileStatus Status { get; set; }
    public int RecordCount { get; set; }
    public string? ErrorMessage { get; set; }
    public ICollection<DataRecord> Records { get; set; } = new List<DataRecord>();
}

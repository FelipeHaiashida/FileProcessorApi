namespace FileProcessorApi.DTOs;

public class UploadedFileDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public int RecordCount { get; set; }
    public string? ErrorMessage { get; set; }
}

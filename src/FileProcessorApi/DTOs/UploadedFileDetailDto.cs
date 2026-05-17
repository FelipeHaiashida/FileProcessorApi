namespace FileProcessorApi.DTOs;

public class UploadedFileDetailDto : UploadedFileDto
{
    public List<DataRecordDto> Records { get; set; } = new();
}

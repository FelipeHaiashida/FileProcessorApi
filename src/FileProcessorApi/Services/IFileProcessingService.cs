using FileProcessorApi.Models;

namespace FileProcessorApi.Services;

public interface IFileProcessingService
{
    Task<UploadedFile> ProcessFileAsync(IFormFile file);
    Task<List<UploadedFile>> GetAllFilesAsync();
    Task<UploadedFile?> GetFileWithRecordsAsync(int id);
    Task<(List<DataRecord> Items, int Total)> GetRecordsPagedAsync(int page, int pageSize);
}

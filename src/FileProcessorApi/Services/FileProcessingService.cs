using System.Text.Json;
using FileProcessorApi.Data;
using FileProcessorApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FileProcessorApi.Services;

public class FileProcessingService : IFileProcessingService
{
    private readonly AppDbContext _db;
    private readonly ParserFactory _parserFactory;

    public FileProcessingService(AppDbContext db, ParserFactory parserFactory)
    {
        _db = db;
        _parserFactory = parserFactory;
    }

    public async Task<UploadedFile> ProcessFileAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileType = extension switch
        {
            ".csv" => FileType.Csv,
            ".json" => FileType.Json,
            ".xlsx" => FileType.Excel,
            _ => throw new BadHttpRequestException(
                $"Tipo de arquivo não suportado: '{extension}'. Aceitos: .csv, .json, .xlsx")
        };

        var uploadedFile = new UploadedFile
        {
            FileName = file.FileName,
            FileType = fileType,
            UploadedAt = DateTime.UtcNow,
            Status = FileStatus.Processing
        };
        _db.UploadedFiles.Add(uploadedFile);
        await _db.SaveChangesAsync();

        try
        {
            var parser = _parserFactory.GetParser(fileType);
            var rows = await parser.ParseAsync(file.OpenReadStream());

            var records = rows.Select((row, index) => new DataRecord
            {
                UploadedFileId = uploadedFile.Id,
                RowIndex = index,
                Data = JsonSerializer.Serialize(row),
                ProcessedAt = DateTime.UtcNow
            }).ToList();

            _db.DataRecords.AddRange(records);
            uploadedFile.Status = FileStatus.Completed;
            uploadedFile.RecordCount = records.Count;
        }
        catch (Exception ex)
        {
            uploadedFile.Status = FileStatus.Failed;
            uploadedFile.ErrorMessage = ex.Message;
        }

        await _db.SaveChangesAsync();
        return uploadedFile;
    }

    public Task<List<UploadedFile>> GetAllFilesAsync() =>
        _db.UploadedFiles.OrderByDescending(f => f.UploadedAt).ToListAsync();

    public Task<UploadedFile?> GetFileWithRecordsAsync(int id) =>
        _db.UploadedFiles
            .Include(f => f.Records.OrderBy(r => r.RowIndex))
            .FirstOrDefaultAsync(f => f.Id == id);

    public async Task<(List<DataRecord> Items, int Total)> GetRecordsPagedAsync(int page, int pageSize)
    {
        var query = _db.DataRecords
            .OrderBy(r => r.UploadedFileId)
            .ThenBy(r => r.RowIndex);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }
}

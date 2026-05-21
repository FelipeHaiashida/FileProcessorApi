using FileProcessorApi.DTOs;
using FileProcessorApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileProcessorApi.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController : ControllerBase
{
    private readonly IFileProcessingService _service;

    public FilesController(IFileProcessingService service) => _service = service;

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Nenhum arquivo enviado.");

        var result = await _service.ProcessFileAsync(file);
        var dto = MapToDto(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, dto);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var files = await _service.GetAllFilesAsync();
        return Ok(files.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var file = await _service.GetFileWithRecordsAsync(id);
        if (file == null) return NotFound();

        var dto = new UploadedFileDetailDto
        {
            Id = file.Id,
            FileName = file.FileName,
            FileType = file.FileType.ToString(),
            UploadedAt = file.UploadedAt,
            Status = file.Status.ToString(),
            RecordCount = file.RecordCount,
            ErrorMessage = file.ErrorMessage,
            Records = file.Records.Select(DataRecordDto.From).ToList()
        };
        return Ok(dto);
    }

    private static UploadedFileDto MapToDto(Models.UploadedFile f) => new()
    {
        Id = f.Id,
        FileName = f.FileName,
        FileType = f.FileType.ToString(),
        UploadedAt = f.UploadedAt,
        Status = f.Status.ToString(),
        RecordCount = f.RecordCount,
        ErrorMessage = f.ErrorMessage
    };
}

using FileProcessorApi.DTOs;
using FileProcessorApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileProcessorApi.Controllers;

[ApiController]
[Route("api/records")]
public class RecordsController : ControllerBase
{
    private readonly IFileProcessingService _service;

    public RecordsController(IFileProcessingService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize is < 1 or > 100) pageSize = 20;

        var (items, total) = await _service.GetRecordsPagedAsync(page, pageSize);
        var result = new PagedResultDto<DataRecordDto>
        {
            Items = items.Select(DataRecordDto.From).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize)
        };
        return Ok(result);
    }
}

using Microsoft.AspNetCore.Mvc;
using TollSystem.Shared.Common;
using TollSystem.TollManagement.Abstraction;
using TollSystem.TollManagement.DTOs;

namespace TollSystem.Api.Controllers;

[ApiController]
[Route("api/logs")]
public sealed class TollLogsController : ControllerBase
{
    private readonly ITollLogService _tollLogService;

    private readonly ILogger<TollLogsController> _logger;

    public TollLogsController(ITollLogService tollLogService, ILogger<TollLogsController> logger)
    {
        _tollLogService = tollLogService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<TollLogResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TollLogResponse>>>> GetAll(CancellationToken cancellationToken)
    {
        var logs = await _tollLogService.GetAllAsync(cancellationToken);
        _logger.LogDebug("Returned {Count} toll logs", logs.Count);
        return Ok(ApiResponse<IReadOnlyList<TollLogResponse>>.Ok(logs));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TollLogResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<TollLogResponse>>> Create(
        [FromBody] CreateTollLogRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _tollLogService.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<TollLogResponse>.Ok(created));
    }
}

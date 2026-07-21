using Microsoft.AspNetCore.Mvc;
using AegisFlow.Application.Services;

namespace AegisFlow.Api.Controllers;

/// <summary>
/// Forensic Audit Trail API endpoint'leri.
/// Audit log sorgulama ve manuel audit tetikleme.
/// </summary>
[ApiController]
[Route("api/audit")]
public class AuditController : ControllerBase
{
    private readonly IIntegrityDashboardService _integrityService;

    public AuditController(IIntegrityDashboardService integrityService) =>
        _integrityService = integrityService;

    /// <summary>Son audit loglarını getir.</summary>
    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs([FromQuery] string? jobId = null) =>
        Ok(await _integrityService.GetAuditLogsAsync(jobId));

    /// <summary>Belirli bir job için manuel audit tetikle.</summary>
    [HttpPost("trigger/{jobId}")]
    public async Task<IActionResult> TriggerAudit(string jobId)
    {
        try
        {
            var result = await _integrityService.TriggerManualAuditAsync(jobId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using AegisFlow.Application.Services;

namespace AegisFlow.Api.Controllers;

/// <summary>
/// Zero-Trust Integrity Dashboard API endpoint'leri.
/// Audit tetikleme, karantina yönetimi ve epoch seal sorgulama.
/// </summary>
[ApiController]
[Route("api/integrity")]
public class IntegrityController : ControllerBase
{
    private readonly IIntegrityDashboardService _integrityService;

    public IntegrityController(IIntegrityDashboardService integrityService) =>
        _integrityService = integrityService;

    /// <summary>Dashboard özet verileri.</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard() =>
        Ok(await _integrityService.GetDashboardAsync());

    /// <summary>Belirli bir job için epoch seal bilgisi.</summary>
    [HttpGet("seal/{jobId}")]
    public async Task<IActionResult> GetSeal(string jobId)
    {
        var seal = await _integrityService.GetEpochSealAsync(jobId);
        return seal is null ? NotFound(new { error = "Epoch seal bulunamadı." }) : Ok(seal);
    }

    /// <summary>Belirli bir job'un karantina durumu.</summary>
    [HttpGet("quarantine/{jobId}")]
    public async Task<IActionResult> GetQuarantineStatus(string jobId)
    {
        var status = await _integrityService.GetQuarantineStatusAsync(jobId);
        return status is null
            ? Ok(new { jobId, isQuarantined = false })
            : Ok(status);
    }

    /// <summary>Karantinayı kaldır (admin işlemi).</summary>
    [HttpPost("quarantine/{jobId}/release")]
    public async Task<IActionResult> ReleaseQuarantine(string jobId, [FromQuery] string user = "admin")
    {
        try
        {
            await _integrityService.ReleaseQuarantineAsync(jobId, user);
            return Ok(new { message = $"Karantina kaldırıldı: {jobId}", releasedBy = user });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

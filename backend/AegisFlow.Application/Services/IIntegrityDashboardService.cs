using AegisFlow.Application.DTOs;

namespace AegisFlow.Application.Services;

/// <summary>
/// Frontend Integrity Dashboard için veri toplama servisi.
/// </summary>
public interface IIntegrityDashboardService
{
    Task<IntegrityDashboardDto> GetDashboardAsync();
    Task<AuditLogDto> TriggerManualAuditAsync(string jobId);
    Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync(string? jobId = null);
    Task<QuarantineStatusDto?> GetQuarantineStatusAsync(string jobId);
    Task ReleaseQuarantineAsync(string jobId, string releasedBy);
    Task<EpochSealDto?> GetEpochSealAsync(string jobId);
}

using AegisFlow.Application.DTOs;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Enums;
using AegisFlow.Domain.Interfaces;

namespace AegisFlow.Application.Services;

/// <summary>
/// Integrity Dashboard servisi — frontend için bütünlük verilerini
/// toplar, audit tetikler ve karantina yönetimi sağlar.
/// </summary>
public class IntegrityDashboardService : IIntegrityDashboardService
{
    private readonly ISentinelAuditService _sentinelEngine;
    private readonly IQuarantineService _quarantineEnforcer;
    private readonly IAuditLogRepository _auditLogStore;
    private readonly IEpochSealRepository _sealStore;
    private readonly IAnalysisJobRepository _jobRepository;
    private readonly IQuarantineRepository _quarantineStore;

    public IntegrityDashboardService(
        ISentinelAuditService sentinelEngine,
        IQuarantineService quarantineEnforcer,
        IAuditLogRepository auditLogStore,
        IEpochSealRepository sealStore,
        IAnalysisJobRepository jobRepository,
        IQuarantineRepository quarantineStore)
    {
        _sentinelEngine = sentinelEngine;
        _quarantineEnforcer = quarantineEnforcer;
        _auditLogStore = auditLogStore;
        _sealStore = sealStore;
        _jobRepository = jobRepository;
        _quarantineStore = quarantineStore;
    }

    public async Task<IntegrityDashboardDto> GetDashboardAsync()
    {
        var allJobs = (await _jobRepository.GetAllAsync()).ToList();
        var recentAudits = await _auditLogStore.GetRecentAsync(20);
        var activeQuarantines = await _quarantineStore.GetAllActiveAsync();

        return new IntegrityDashboardDto
        {
            TotalJobs = allJobs.Count,
            VerifiedJobs = allJobs.Count(j => j.Status == JobStatus.Completed),
            QuarantinedJobs = allJobs.Count(j => j.Status == JobStatus.Quarantined),
            PendingAuditJobs = allJobs.Count(j => j.Status == JobStatus.Completed && !j.IsQuarantined),
            RecentAudits = recentAudits.Select(MapAuditLogToDto),
            ActiveQuarantines = activeQuarantines.Select(MapQuarantineToDto)
        };
    }

    public async Task<AuditLogDto> TriggerManualAuditAsync(string jobId)
    {
        var auditLog = await _sentinelEngine.ExecuteAuditAsync(jobId, "ManualDashboard");
        return MapAuditLogToDto(auditLog);
    }

    public async Task<IEnumerable<AuditLogDto>> GetAuditLogsAsync(string? jobId = null)
    {
        var logs = jobId is not null
            ? await _auditLogStore.GetByJobIdAsync(jobId)
            : await _auditLogStore.GetRecentAsync(100);

        return logs.Select(MapAuditLogToDto);
    }

    public async Task<QuarantineStatusDto?> GetQuarantineStatusAsync(string jobId)
    {
        var record = await _quarantineEnforcer.GetActiveQuarantineAsync(jobId);
        return record is null ? null : MapQuarantineToDto(record);
    }

    public async Task ReleaseQuarantineAsync(string jobId, string releasedBy) =>
        await _quarantineEnforcer.ReleaseQuarantineAsync(jobId, releasedBy);

    public async Task<EpochSealDto?> GetEpochSealAsync(string jobId)
    {
        var seal = await _sealStore.GetByJobIdAsync(jobId);
        return seal is null ? null : MapSealToDto(seal);
    }

    // ── Mapping Yardımcıları ─────────────────────────────────────

    private static AuditLogDto MapAuditLogToDto(IntegrityAuditLog log) => new()
    {
        Id = log.Id,
        JobId = log.JobId,
        Verdict = log.Verdict.ToString(),
        BrokenAtIndex = log.BrokenAtIndex,
        ExpectedHash = log.ExpectedHash,
        ActualHash = log.ActualHash,
        SealValid = log.SealValid,
        ScannedRecordCount = log.ScannedRecordCount,
        AuditDurationMs = log.AuditDurationMs,
        Message = log.Message,
        TriggerSource = log.TriggerSource,
        AuditedAtUtc = log.AuditedAtUtc
    };

    private static QuarantineStatusDto MapQuarantineToDto(QuarantineRecord record) => new()
    {
        Id = record.Id,
        JobId = record.JobId,
        Reason = record.Reason.ToString(),
        IsActive = record.IsActive,
        QuarantinedAtUtc = record.QuarantinedAtUtc,
        ReleasedAtUtc = record.ReleasedAtUtc,
        ReleasedBy = record.ReleasedBy,
        Description = record.Description
    };

    private static EpochSealDto MapSealToDto(EpochSeal seal) => new()
    {
        Id = seal.Id,
        JobId = seal.JobId,
        FinalChainHash = seal.FinalChainHash,
        RecordCount = seal.RecordCount,
        SealSignature = seal.SealSignature,
        SealedAtUtc = seal.SealedAtUtc,
        LastVerificationResult = seal.LastVerificationResult,
        LastVerifiedAtUtc = seal.LastVerifiedAtUtc
    };
}

using Microsoft.Extensions.Logging;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Enums;
using AegisFlow.Domain.Interfaces;

namespace AegisFlow.Infrastructure.Services;

/// <summary>
/// Quarantine Protocol — veri bütünlüğü ihlali tespit edilen job'ları
/// otomatik olarak karantinaya alır ve erişimini kısıtlar.
/// </summary>
public class QuarantineService : IQuarantineService
{
    private readonly IQuarantineRepository _quarantineStore;
    private readonly IAnalysisJobRepository _jobRepository;
    private readonly ILogger<QuarantineService> _logger;

    public QuarantineService(
        IQuarantineRepository quarantineStore,
        IAnalysisJobRepository jobRepository,
        ILogger<QuarantineService> logger)
    {
        _quarantineStore = quarantineStore;
        _jobRepository = jobRepository;
        _logger = logger;
    }

    public async Task<QuarantineRecord> EnforceQuarantineAsync(string jobId,
        QuarantineReason reason, string? auditLogId = null, string? description = null)
    {
        // Zaten karantinada mı kontrol et
        var existing = await _quarantineStore.GetActiveByJobIdAsync(jobId);
        if (existing is not null)
        {
            _logger.LogWarning("Job zaten karantinada: {JobId}", jobId);
            return existing;
        }

        // Karantina kaydı oluştur
        var quarantineRecord = new QuarantineRecord
        {
            Id = Guid.NewGuid().ToString(),
            JobId = jobId,
            Reason = reason,
            AuditLogId = auditLogId,
            IsActive = true,
            Description = description ?? $"Karantina gerekçesi: {reason}",
            QuarantinedAtUtc = DateTime.UtcNow
        };

        await _quarantineStore.CreateAsync(quarantineRecord);

        // Job durumunu güncelle
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job is not null)
        {
            job.Status = JobStatus.Quarantined;
            job.IsQuarantined = true;
            await _jobRepository.UpdateAsync(job);
        }

        _logger.LogCritical(
            "🚨 QUARANTINE ENFORCED: job={JobId} reason={Reason} auditRef={AuditLogId}",
            jobId, reason, auditLogId);

        return quarantineRecord;
    }

    public async Task ReleaseQuarantineAsync(string jobId, string releasedBy)
    {
        var record = await _quarantineStore.GetActiveByJobIdAsync(jobId);
        if (record is null)
        {
            _logger.LogWarning("Aktif karantina bulunamadı: {JobId}", jobId);
            return;
        }

        record.IsActive = false;
        record.ReleasedAtUtc = DateTime.UtcNow;
        record.ReleasedBy = releasedBy;
        await _quarantineStore.UpdateAsync(record);

        // Job durumunu geri al
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job is not null)
        {
            job.Status = JobStatus.Completed;
            job.IsQuarantined = false;
            await _jobRepository.UpdateAsync(job);
        }

        _logger.LogInformation("Karantina kaldırıldı: job={JobId} releasedBy={User}", jobId, releasedBy);
    }

    public async Task<bool> IsQuarantinedAsync(string jobId)
    {
        var record = await _quarantineStore.GetActiveByJobIdAsync(jobId);
        return record is not null;
    }

    public async Task<QuarantineRecord?> GetActiveQuarantineAsync(string jobId) =>
        await _quarantineStore.GetActiveByJobIdAsync(jobId);
}

using System.Diagnostics;
using Microsoft.Extensions.Logging;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Enums;
using AegisFlow.Domain.Interfaces;

namespace AegisFlow.Infrastructure.Services;

/// <summary>
/// Sentinel Audit Engine — hash-chain ve epoch seal bütünlüğünü
/// denetleyen, ihlal tespit eden ve otomatik karantina tetikleyen motor.
/// </summary>
public class SentinelAuditService : ISentinelAuditService
{
    private readonly IHashChainService _chainVerifier;
    private readonly IEpochSealService _sealForge;
    private readonly IQuarantineService _quarantineEnforcer;
    private readonly IAnalysisJobRepository _jobRepository;
    private readonly IAuditLogRepository _auditLogStore;
    private readonly ILogger<SentinelAuditService> _logger;

    public SentinelAuditService(
        IHashChainService chainVerifier,
        IEpochSealService sealForge,
        IQuarantineService quarantineEnforcer,
        IAnalysisJobRepository jobRepository,
        IAuditLogRepository auditLogStore,
        ILogger<SentinelAuditService> logger)
    {
        _chainVerifier = chainVerifier;
        _sealForge = sealForge;
        _quarantineEnforcer = quarantineEnforcer;
        _jobRepository = jobRepository;
        _auditLogStore = auditLogStore;
        _logger = logger;
    }

    public async Task<IntegrityAuditLog> ExecuteAuditAsync(string jobId, string triggerSource = "Manual")
    {
        var stopwatch = Stopwatch.StartNew();
        var auditLog = new IntegrityAuditLog
        {
            Id = Guid.NewGuid().ToString(),
            JobId = jobId,
            TriggerSource = triggerSource,
            AuditedAtUtc = DateTime.UtcNow
        };

        try
        {
            // Adım 1: Hash-chain doğrulaması
            var (chainValid, brokenAtIndex) = await _chainVerifier.VerifyChainAsync(jobId);

            // Adım 2: Epoch seal doğrulaması
            var sealValid = await _sealForge.VerifySealAsync(jobId);

            auditLog.SealValid = sealValid;
            auditLog.BrokenAtIndex = brokenAtIndex;

            if (chainValid && sealValid)
            {
                auditLog.Verdict = AuditVerdict.TrustVerified;
                auditLog.Message = "Hash-chain ve epoch seal doğrulaması başarılı. Veri bütünlüğü sağlam.";
                _logger.LogInformation("Sentinel TRUST_VERIFIED: job={JobId}", jobId);
            }
            else if (!chainValid)
            {
                auditLog.Verdict = AuditVerdict.BreachDetected;
                auditLog.Message = $"Hash-chain kırılması tespit edildi: kayıt indeksi {brokenAtIndex}. " +
                    "Veritabanında izinsiz değişiklik yapılmış olabilir.";
                _logger.LogCritical("Sentinel BREACH_DETECTED: job={JobId} brokenAt={Index}", jobId, brokenAtIndex);

                // Otomatik karantina tetikle
                await _quarantineEnforcer.EnforceQuarantineAsync(
                    jobId, QuarantineReason.ChainBroken, auditLog.Id,
                    $"Sentinel otomatik karantina: zincir kırılması indeks {brokenAtIndex}");
            }
            else // chain valid but seal invalid
            {
                auditLog.Verdict = AuditVerdict.SealMismatch;
                auditLog.Message = "Epoch seal tutarsızlığı tespit edildi. " +
                    "Kayıt sayısı veya son hash değeri seal ile uyuşmuyor.";
                _logger.LogCritical("Sentinel SEAL_MISMATCH: job={JobId}", jobId);

                await _quarantineEnforcer.EnforceQuarantineAsync(
                    jobId, QuarantineReason.SealTampered, auditLog.Id,
                    "Sentinel otomatik karantina: epoch seal tutarsızlığı");
            }
        }
        catch (Exception ex)
        {
            auditLog.Verdict = AuditVerdict.AuditFaulted;
            auditLog.Message = $"Audit sırasında hata oluştu: {ex.Message}";
            _logger.LogError(ex, "Sentinel AUDIT_FAULTED: job={JobId}", jobId);
        }
        finally
        {
            stopwatch.Stop();
            auditLog.AuditDurationMs = stopwatch.ElapsedMilliseconds;
            await _auditLogStore.CreateAsync(auditLog);
        }

        return auditLog;
    }

    public async Task<IEnumerable<IntegrityAuditLog>> ExecuteFullScanAsync()
    {
        _logger.LogInformation("Sentinel full scan başlatılıyor...");
        var allJobs = await _jobRepository.GetAllAsync();
        var completedJobs = allJobs.Where(j => j.Status == JobStatus.Completed);

        var auditResults = new List<IntegrityAuditLog>();

        foreach (var job in completedJobs)
        {
            var auditLog = await ExecuteAuditAsync(job.Id, "SentinelScheduler");
            auditResults.Add(auditLog);
        }

        var breachCount = auditResults.Count(a => a.Verdict != AuditVerdict.TrustVerified);
        _logger.LogInformation("Sentinel full scan tamamlandı: {Total} job tarandı, {Breaches} ihlal tespit edildi",
            auditResults.Count, breachCount);

        return auditResults;
    }
}

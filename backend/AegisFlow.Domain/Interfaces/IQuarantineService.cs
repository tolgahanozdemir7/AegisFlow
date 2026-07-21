using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Enums;

namespace AegisFlow.Domain.Interfaces;

/// <summary>
/// Quarantine Protocol — hash-chain kırılması tespit edilen job'ları
/// otomatik olarak karantinaya alan ve kilitleyen servis.
/// </summary>
public interface IQuarantineService
{
    /// <summary>Belirli bir job'u karantinaya alır.</summary>
    Task<QuarantineRecord> EnforceQuarantineAsync(string jobId, QuarantineReason reason,
        string? auditLogId = null, string? description = null);

    /// <summary>Karantinayı kaldırır (admin onayı gerektirir).</summary>
    Task ReleaseQuarantineAsync(string jobId, string releasedBy);

    /// <summary>Job'un karantina durumunu kontrol eder.</summary>
    Task<bool> IsQuarantinedAsync(string jobId);

    /// <summary>Aktif karantina kaydını getirir.</summary>
    Task<QuarantineRecord?> GetActiveQuarantineAsync(string jobId);
}

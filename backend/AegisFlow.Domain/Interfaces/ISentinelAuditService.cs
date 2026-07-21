using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Enums;

namespace AegisFlow.Domain.Interfaces;

/// <summary>
/// Sentinel Audit Engine — hash-chain ve epoch seal bütünlüğünü
/// periyodik olarak denetleyen ve ihlal tespit eden servis.
/// </summary>
public interface ISentinelAuditService
{
    /// <summary>
    /// Belirli bir job için tam bütünlük denetimi gerçekleştirir.
    /// Hash-chain doğrulaması + epoch seal doğrulaması + forensic log yazımı.
    /// </summary>
    Task<IntegrityAuditLog> ExecuteAuditAsync(string jobId, string triggerSource = "Manual");

    /// <summary>
    /// Tamamlanmış tüm job'ları tarar ve bütünlük denetimi yapar.
    /// Arka plan zamanlayıcısı tarafından çağrılır.
    /// </summary>
    Task<IEnumerable<IntegrityAuditLog>> ExecuteFullScanAsync();
}

using AegisFlow.Domain.Entities;

namespace AegisFlow.Domain.Interfaces;

/// <summary>
/// Karantina kaydı depolama ve sorgulama operasyonları.
/// </summary>
public interface IQuarantineRepository
{
    Task<QuarantineRecord> CreateAsync(QuarantineRecord record);
    Task<QuarantineRecord?> GetActiveByJobIdAsync(string jobId);
    Task<IEnumerable<QuarantineRecord>> GetAllActiveAsync();
    Task UpdateAsync(QuarantineRecord record);
}

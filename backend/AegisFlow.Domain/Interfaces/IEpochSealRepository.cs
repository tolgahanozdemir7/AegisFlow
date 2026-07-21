using AegisFlow.Domain.Entities;

namespace AegisFlow.Domain.Interfaces;

/// <summary>
/// Epoch seal depolama ve sorgulama operasyonları.
/// </summary>
public interface IEpochSealRepository
{
    Task<EpochSeal> CreateAsync(EpochSeal seal);
    Task<EpochSeal?> GetByJobIdAsync(string jobId);
    Task UpdateAsync(EpochSeal seal);
}

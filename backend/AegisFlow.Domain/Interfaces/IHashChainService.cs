using AegisFlow.Domain.Entities;

namespace AegisFlow.Domain.Interfaces;

public interface IHashChainService
{
    Task<(bool IsValid, int? BrokenAtIndex)> VerifyChainAsync(string jobId);
}

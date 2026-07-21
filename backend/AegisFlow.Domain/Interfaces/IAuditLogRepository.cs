using AegisFlow.Domain.Entities;

namespace AegisFlow.Domain.Interfaces;

/// <summary>
/// Forensic audit log depolama ve sorgulama operasyonları.
/// </summary>
public interface IAuditLogRepository
{
    Task<IntegrityAuditLog> CreateAsync(IntegrityAuditLog log);
    Task<IEnumerable<IntegrityAuditLog>> GetByJobIdAsync(string jobId);
    Task<IEnumerable<IntegrityAuditLog>> GetRecentAsync(int limit = 50);
}

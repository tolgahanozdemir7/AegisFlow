using MongoDB.Driver;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Interfaces;
using AegisFlow.Infrastructure.Mongo;

namespace AegisFlow.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly IMongoCollection<IntegrityAuditLog> _collection;

    public AuditLogRepository(MongoDbContext context) =>
        _collection = context.AuditLogs;

    public async Task<IntegrityAuditLog> CreateAsync(IntegrityAuditLog log)
    {
        await _collection.InsertOneAsync(log);
        return log;
    }

    public async Task<IEnumerable<IntegrityAuditLog>> GetByJobIdAsync(string jobId) =>
        await _collection.Find(a => a.JobId == jobId)
            .SortByDescending(a => a.AuditedAtUtc)
            .ToListAsync();

    public async Task<IEnumerable<IntegrityAuditLog>> GetRecentAsync(int limit = 50) =>
        await _collection.Find(_ => true)
            .SortByDescending(a => a.AuditedAtUtc)
            .Limit(limit)
            .ToListAsync();
}

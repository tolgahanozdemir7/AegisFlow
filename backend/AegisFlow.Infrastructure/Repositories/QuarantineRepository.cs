using MongoDB.Driver;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Interfaces;
using AegisFlow.Infrastructure.Mongo;

namespace AegisFlow.Infrastructure.Repositories;

public class QuarantineRepository : IQuarantineRepository
{
    private readonly IMongoCollection<QuarantineRecord> _collection;

    public QuarantineRepository(MongoDbContext context) =>
        _collection = context.QuarantineRecords;

    public async Task<QuarantineRecord> CreateAsync(QuarantineRecord record)
    {
        await _collection.InsertOneAsync(record);
        return record;
    }

    public async Task<QuarantineRecord?> GetActiveByJobIdAsync(string jobId) =>
        await _collection.Find(q => q.JobId == jobId && q.IsActive)
            .SortByDescending(q => q.QuarantinedAtUtc)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<QuarantineRecord>> GetAllActiveAsync() =>
        await _collection.Find(q => q.IsActive)
            .SortByDescending(q => q.QuarantinedAtUtc)
            .ToListAsync();

    public async Task UpdateAsync(QuarantineRecord record)
    {
        var filter = Builders<QuarantineRecord>.Filter.Eq(q => q.Id, record.Id);
        await _collection.ReplaceOneAsync(filter, record);
    }
}

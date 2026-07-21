using MongoDB.Driver;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Interfaces;
using AegisFlow.Infrastructure.Mongo;

namespace AegisFlow.Infrastructure.Repositories;

public class EpochSealRepository : IEpochSealRepository
{
    private readonly IMongoCollection<EpochSeal> _collection;

    public EpochSealRepository(MongoDbContext context) =>
        _collection = context.EpochSeals;

    public async Task<EpochSeal> CreateAsync(EpochSeal seal)
    {
        await _collection.InsertOneAsync(seal);
        return seal;
    }

    public async Task<EpochSeal?> GetByJobIdAsync(string jobId) =>
        await _collection.Find(s => s.JobId == jobId).FirstOrDefaultAsync();

    public async Task UpdateAsync(EpochSeal seal)
    {
        var filter = Builders<EpochSeal>.Filter.Eq(s => s.Id, seal.Id);
        await _collection.ReplaceOneAsync(filter, seal);
    }
}

using GameOver.Infrastructure.Models;
using GameOver.Infrastructure.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GameOver.Nosql;

public class MongoRepository<T> : IRepository<T> where T : class, IDbEntity
{
    private const string CountersCollection = "counters";

    private readonly IMongoCollection<T> _collection;
    private readonly IMongoCollection<BsonDocument> _counters;
    private readonly string _collectionName;

    public MongoRepository(IMongoDatabase database, string collectionName)
    {
        MongoMappings.Register();

        _collectionName = collectionName;
        _collection = database.GetCollection<T>(collectionName);
        _counters = database.GetCollection<BsonDocument>(CountersCollection);
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _collection.Find(ById(id)).FirstOrDefaultAsync()
               ?? throw new KeyNotFoundException($"Документ з Id {id} не знайдено в колекції {_collectionName}.");
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _collection.Find(Builders<T>.Filter.Empty)
            .Sort(Builders<T>.Sort.Ascending("_id"))
            .ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        if (entity.Id == 0)
        {
            entity.Id = await NextIdAsync();
        }

        if (entity.PublicId == Guid.Empty)
        {
            entity.PublicId = Guid.NewGuid();
        }

        await _collection.InsertOneAsync(entity);
    }

    public async Task Update(T entity)
    {
        await _collection.ReplaceOneAsync(ById(entity.Id), entity);
    }

    public async Task Delete(T entity)
    {
        await _collection.DeleteOneAsync(ById(entity.Id));
    }

    public Task<long> CountAsync() => _collection.CountDocumentsAsync(Builders<T>.Filter.Empty);

    public async Task ClearAsync()
    {
        await _collection.DeleteManyAsync(Builders<T>.Filter.Empty);
        await _counters.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", _collectionName));
    }

    private static FilterDefinition<T> ById(int id) => Builders<T>.Filter.Eq("_id", id);

    private async Task<int> NextIdAsync()
    {
        var counterFilter = Builders<BsonDocument>.Filter.Eq("_id", _collectionName);

        if (await _counters.CountDocumentsAsync(counterFilter) == 0)
        {
            var last = await _collection.Find(Builders<T>.Filter.Empty)
                .Sort(Builders<T>.Sort.Descending("_id"))
                .Limit(1)
                .FirstOrDefaultAsync();

            await _counters.UpdateOneAsync(counterFilter,
                Builders<BsonDocument>.Update.SetOnInsert("seq", last?.Id ?? 0),
                new UpdateOptions { IsUpsert = true });
        }

        var counter = await _counters.FindOneAndUpdateAsync(counterFilter,
            Builders<BsonDocument>.Update.Inc("seq", 1),
            new FindOneAndUpdateOptions<BsonDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After });

        return counter["seq"].ToInt32();
    }
}

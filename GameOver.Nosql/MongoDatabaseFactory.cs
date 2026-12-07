using MongoDB.Driver;

namespace GameOver.Nosql;

public static class MongoDatabaseFactory
{
    public static IMongoDatabase Create(string connectionString, string databaseName)
    {
        MongoMappings.Register();

        var settings = MongoClientSettings.FromConnectionString(connectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);

        return new MongoClient(settings).GetDatabase(databaseName);
    }
}

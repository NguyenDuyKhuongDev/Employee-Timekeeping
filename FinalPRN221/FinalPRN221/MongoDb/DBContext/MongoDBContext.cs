using EmpManager.MongoDB.model;
using FinalPRN221.MongoDb.model;
using MongoDB.Driver;

namespace EmpManager.MongoDB.DBContext
{
    public class MongoDBContext
    {
        private readonly IMongoDatabase _database;

        public MongoDBContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration["MongoDB:ConnectionString"]);
            _database = client.GetDatabase(configuration["MongoDB:DatabaseName"]);
        }

        public IMongoCollection<UserAvatar> Avatars => _database.GetCollection<UserAvatar>("Avatars");
        public IMongoCollection<ChatMessage> Messages => _database.GetCollection<ChatMessage>("Message");
    }
}
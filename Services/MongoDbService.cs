using MongoDB.Bson;
using MongoDB.Driver;
using TwitchBotAnalytics.Models;

namespace TwitchBotAnalytics.Services
{
    public class MongoDbService
    {
        private readonly IMongoDatabase _database;

        public MongoDbService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDB")
                ?? "mongodb://localhost:27017";
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase("twitch_bot_analytics");
        }

        public IMongoCollection<ChatMessage> ChatMessages =>
            _database.GetCollection<ChatMessage>("chat_messages");

        public IMongoCollection<BotCommand> BotCommands =>
            _database.GetCollection<BotCommand>("bot_commands");

        public IMongoCollection<BsonDocument> GetCollection(string collectionName) =>
            _database.GetCollection<BsonDocument>(collectionName);

        public IMongoCollection<StreamSession> StreamSessions =>
             _database.GetCollection<StreamSession>("stream_sessions");

        public IMongoCollection<UserActivity> UserActivities =>
            _database.GetCollection<UserActivity>("user_activity");
    }
}
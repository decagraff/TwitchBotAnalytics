using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TwitchBotAnalytics.Models
{
    public class BotCommand
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("command_id")]
        public string CommandId { get; set; } = string.Empty;

        [BsonElement("channel_id")]
        public string ChannelId { get; set; } = string.Empty;

        [BsonElement("username")]
        public string Username { get; set; } = string.Empty;

        [BsonElement("command_name")]
        public string CommandName { get; set; } = string.Empty;

        [BsonElement("parameters")]
        public string Parameters { get; set; } = string.Empty;

        [BsonElement("timestamp")]
        public string Timestamp { get; set; } = string.Empty;

        [BsonElement("response_time_ms")]
        public int ResponseTimeMs { get; set; }

        [BsonElement("success")]
        public bool Success { get; set; }
    }
}
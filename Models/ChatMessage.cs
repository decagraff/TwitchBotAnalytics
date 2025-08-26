using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TwitchBotAnalytics.Models
{
    public class ChatMessage
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("message_id")]
        public string MessageId { get; set; } = string.Empty;

        [BsonElement("channel_id")]
        public string ChannelId { get; set; } = string.Empty;

        [BsonElement("username")]
        public string Username { get; set; } = string.Empty;

        [BsonElement("message")]
        public string Message { get; set; } = string.Empty;

        [BsonElement("timestamp")]
        public string Timestamp { get; set; } = string.Empty;

        [BsonElement("viewer_count")]
        public int ViewerCount { get; set; }

        [BsonElement("user_type")]
        public string UserType { get; set; } = string.Empty;

        [BsonElement("emotes_used")]
        public int EmotesUsed { get; set; }
    }
}
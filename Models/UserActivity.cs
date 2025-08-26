using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TwitchBotAnalytics.Models
{
    public class UserActivity
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("user_id")]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("channel_id")]
        public string ChannelId { get; set; } = string.Empty;

        [BsonElement("username")]
        public string Username { get; set; } = string.Empty;

        [BsonElement("total_messages")]
        public int TotalMessages { get; set; }

        [BsonElement("first_seen")]
        public string FirstSeen { get; set; } = string.Empty;

        [BsonElement("last_seen")]
        public string LastSeen { get; set; } = string.Empty;

        [BsonElement("is_subscriber")]
        public bool IsSubscriber { get; set; }

        [BsonElement("is_moderator")]
        public bool IsModerator { get; set; }

        [BsonElement("follow_date")]
        public string FollowDate { get; set; } = string.Empty;
    }
}
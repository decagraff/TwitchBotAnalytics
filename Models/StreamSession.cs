using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TwitchBotAnalytics.Models
{
    public class StreamSession
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("session_id")]
        public string SessionId { get; set; } = string.Empty;

        [BsonElement("channel_id")]
        public string ChannelId { get; set; } = string.Empty;

        [BsonElement("streamer_name")]
        public string StreamerName { get; set; } = string.Empty;

        [BsonElement("start_time")]
        public string StartTime { get; set; } = string.Empty;

        [BsonElement("end_time")]
        public string EndTime { get; set; } = string.Empty;

        [BsonElement("peak_viewers")]
        public int PeakViewers { get; set; }

        [BsonElement("avg_viewers")]
        public int AvgViewers { get; set; }

        [BsonElement("game_category")]
        public string GameCategory { get; set; } = string.Empty;

        [BsonElement("total_messages")]
        public int TotalMessages { get; set; }
    }
}
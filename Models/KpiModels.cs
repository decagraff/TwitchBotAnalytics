namespace TwitchBotAnalytics.Models
{
    public class ChannelEngagementKpi
    {
        public string ChannelId { get; set; } = string.Empty;
        public int TotalMessages { get; set; }
        public int UniqueUsersCount { get; set; }
        public int AvgViewers { get; set; }
        public double EngagementRate { get; set; }
    }

    public class HourlyActivityKpi
    {
        public int Hour { get; set; }
        public int MessageCount { get; set; }
        public int AvgViewers { get; set; }
        public int ChannelCount { get; set; }
    }

    public class CommandUsageKpi
    {
        public string Command { get; set; } = string.Empty;
        public int UsageCount { get; set; }
        public double SuccessRate { get; set; }
        public int AvgResponseTime { get; set; }
        public int UserCount { get; set; }
    }

    public class GamePopularityKpi
    {
        public string Game { get; set; } = string.Empty;
        public int TotalStreams { get; set; }
        public int TotalViewers { get; set; }
        public double AvgDurationHours { get; set; }
        public int AvgPeakViewers { get; set; }
    }

    public class UserDetailKpi
    {
        public string Username { get; set; } = string.Empty;
        public string ChannelId { get; set; } = string.Empty;
        public int TotalMessages { get; set; }
        public double DaysActive { get; set; }
        public double MessagesPerDay { get; set; }
        public bool IsSubscriber { get; set; }
        public bool IsModerator { get; set; }
        public string EngagementLevel { get; set; } = string.Empty;
    }

    public class UserSearchResult
    {
        public string Username { get; set; } = string.Empty;
        public string ChannelId { get; set; } = string.Empty;
        public int TotalMessages { get; set; }
        public bool IsSubscriber { get; set; }
        public bool IsModerator { get; set; }
    }

    public class ChannelDetailKpi
    {
        public string ChannelId { get; set; } = string.Empty;
        public int TotalMessages { get; set; }
        public int UniqueUsersCount { get; set; }
        public int AvgViewers { get; set; }
        public int PeakViewers { get; set; }
        public int TotalEmotes { get; set; }
        public int SubscriberCount { get; set; }
        public int ModeratorCount { get; set; }
        public double SubscriberRate { get; set; }
    }

    public class CommandDetailKpi
    {
        public string CommandName { get; set; } = string.Empty;
        public int TotalUsage { get; set; }
        public double OverallSuccessRate { get; set; }
        public int AvgResponseTime { get; set; }
        public int UniqueUsers { get; set; }
        public int UniqueChannels { get; set; }
        public int TotalParameters { get; set; }
        public string MostCommonParameter { get; set; } = string.Empty;
    }

    public class CommandPerformanceKpi
    {
        public int Hour { get; set; }
        public int UsageCount { get; set; }
        public double SuccessRate { get; set; }
        public int AvgResponseTime { get; set; }
    }

    public class CommandChannelKpi
    {
        public string ChannelId { get; set; } = string.Empty;
        public int UsageCount { get; set; }
        public double SuccessRate { get; set; }
        public int AvgResponseTime { get; set; }
    }

    public class GameDetailKpi
    {
        public string GameCategory { get; set; } = string.Empty;
        public int TotalStreams { get; set; }
        public int TotalViewers { get; set; }
        public double AvgStreamDuration { get; set; }
        public int AvgPeakViewers { get; set; }
        public int TotalMessages { get; set; }
        public int UniqueStreamers { get; set; }
        public double EngagementRate { get; set; }
    }

    public class GameStreamKpi
    {
        public string ChannelId { get; set; } = string.Empty;
        public int StreamCount { get; set; }
        public double AvgDuration { get; set; }
        public int AvgViewers { get; set; }
        public int TotalMessages { get; set; }
    }

    public class GameEngagementKpi
    {
        public int Hour { get; set; }
        public int StreamCount { get; set; }
        public int AvgViewers { get; set; }
        public int MessageCount { get; set; }
    }

    public class ReportTemplate
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string EstimatedTime { get; set; } = string.Empty;
    }

    public class ReportSummary
    {
        public string ReportType { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
        public string DateRange { get; set; } = string.Empty;
        public object Data { get; set; } = new();
    }
    public class OverviewReportData
    {
        public int TotalChannels { get; set; }
        public int TotalMessages { get; set; }
        public int TotalUsers { get; set; }
        public int TotalCommands { get; set; }
        public double AvgSuccessRate { get; set; }
        public int PeakHour { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TwitchBotAnalytics.Models;
using TwitchBotAnalytics.Services;

namespace TwitchBotAnalytics.Pages.Dashboard
{
    public class ChannelsModel : PageModel
    {
        private readonly KpiService _kpiService;

        public ChannelsModel(KpiService kpiService)
        {
            _kpiService = kpiService;
        }

        public List<ChannelEngagementKpi> AllChannels { get; set; } = new();
        public ChannelDetailKpi? SelectedChannel { get; set; }
        public List<HourlyActivityKpi> ChannelHourlyActivity { get; set; } = new();
        public List<CommandUsageKpi> ChannelCommands { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ChannelFilter { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                AllChannels = await _kpiService.GetTopChannelsByEngagementAsync();

                if (!string.IsNullOrEmpty(ChannelFilter))
                {
                    SelectedChannel = await _kpiService.GetChannelDetailAsync(ChannelFilter);
                    ChannelHourlyActivity = await _kpiService.GetChannelHourlyActivityAsync(ChannelFilter);
                    ChannelCommands = await _kpiService.GetChannelCommandsAsync(ChannelFilter);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading channel data: {ex.Message}");
            }
        }
    }
}
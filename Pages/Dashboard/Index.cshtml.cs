using Microsoft.AspNetCore.Mvc.RazorPages;
using TwitchBotAnalytics.Models;
using TwitchBotAnalytics.Services;

namespace TwitchBotAnalytics.Pages.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly KpiService _kpiService;

        public IndexModel(KpiService kpiService)
        {
            _kpiService = kpiService;
        }

        public List<ChannelEngagementKpi> TopChannels { get; set; } = new();
        public List<HourlyActivityKpi> HourlyActivity { get; set; } = new();
        public List<CommandUsageKpi> TopCommands { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                TopChannels = await _kpiService.GetTopChannelsByEngagementAsync();
                HourlyActivity = await _kpiService.GetHourlyActivityAsync();
                TopCommands = await _kpiService.GetTopCommandsAsync();

                // DEBUG: Agregar estos logs
                Console.WriteLine($"TopChannels count: {TopChannels.Count}");
                Console.WriteLine($"HourlyActivity count: {HourlyActivity.Count}");
                Console.WriteLine($"TopCommands count: {TopCommands.Count}");

                if (TopCommands.Any())
                {
                    Console.WriteLine($"First command: {TopCommands.First().Command} - {TopCommands.First().UsageCount}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading dashboard data: {ex.Message}");
            }
        }
    }
}
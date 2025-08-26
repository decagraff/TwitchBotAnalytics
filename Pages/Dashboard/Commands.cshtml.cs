using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TwitchBotAnalytics.Models;
using TwitchBotAnalytics.Services;

namespace TwitchBotAnalytics.Pages.Dashboard
{
    public class CommandsModel : PageModel
    {
        private readonly KpiService _kpiService;

        public CommandsModel(KpiService kpiService)
        {
            _kpiService = kpiService;
        }

        public List<CommandUsageKpi> AllCommands { get; set; } = new();
        public CommandDetailKpi? SelectedCommand { get; set; }
        public List<CommandPerformanceKpi> CommandPerformance { get; set; } = new();
        public List<CommandChannelKpi> CommandChannels { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? CommandFilter { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                AllCommands = await _kpiService.GetTopCommandsAsync();

                if (!string.IsNullOrEmpty(CommandFilter))
                {
                    SelectedCommand = await _kpiService.GetCommandDetailAsync(CommandFilter);
                    CommandPerformance = await _kpiService.GetCommandPerformanceAsync(CommandFilter);
                    CommandChannels = await _kpiService.GetCommandChannelsAsync(CommandFilter);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading command data: {ex.Message}");
            }
        }
    }
}
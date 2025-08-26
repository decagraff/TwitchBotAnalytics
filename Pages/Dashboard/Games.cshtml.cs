using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TwitchBotAnalytics.Models;
using TwitchBotAnalytics.Services;

namespace TwitchBotAnalytics.Pages.Dashboard
{
    public class GamesModel : PageModel
    {
        private readonly KpiService _kpiService;

        public GamesModel(KpiService kpiService)
        {
            _kpiService = kpiService;
        }

        public List<GamePopularityKpi> AllGames { get; set; } = new();
        public GameDetailKpi? SelectedGame { get; set; }
        public List<GameStreamKpi> GameStreams { get; set; } = new();
        public List<GameEngagementKpi> GameEngagement { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? GameFilter { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                AllGames = await _kpiService.GetGamePopularityAsync();

                if (!string.IsNullOrEmpty(GameFilter))
                {
                    SelectedGame = await _kpiService.GetGameDetailAsync(GameFilter);
                    GameStreams = await _kpiService.GetGameStreamsAsync(GameFilter);
                    GameEngagement = await _kpiService.GetGameEngagementAsync(GameFilter);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading game data: {ex.Message}");
            }
        }
    }
}
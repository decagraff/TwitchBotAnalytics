using Microsoft.AspNetCore.Mvc;
using TwitchBotAnalytics.Services;

namespace TwitchBotAnalytics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly KpiService _kpiService;

        public AnalyticsController(KpiService kpiService)
        {
            _kpiService = kpiService;
        }

        [HttpGet("channels")]
        public async Task<IActionResult> GetChannels()
        {
            var channels = await _kpiService.GetTopChannelsByEngagementAsync();
            return Ok(channels);
        }

        [HttpGet("hourly-activity")]
        public async Task<IActionResult> GetHourlyActivity()
        {
            var activity = await _kpiService.GetHourlyActivityAsync();
            return Ok(activity);
        }

        [HttpGet("commands")]
        public async Task<IActionResult> GetCommands()
        {
            var commands = await _kpiService.GetTopCommandsAsync();
            return Ok(commands);
        }

        [HttpGet("search-users/{term}")]
        public async Task<IActionResult> SearchUsers(string term)
        {
            var users = await _kpiService.SearchUsersAsync(term);
            return Ok(users);
        }

        [HttpGet("user-detail/{username}")]
        public async Task<IActionResult> GetUserDetail(string username)
        {
            var user = await _kpiService.GetUserDetailAsync(username);
            if (user == null)
            {
                return NotFound($"User '{username}' not found");
            }
            return Ok(user);
        }

        [HttpGet("connection-status")]
        public async Task<IActionResult> GetConnectionStatus()
        {
            var status = await _kpiService.GetConnectionStatusAsync();
            return Ok(status);
        }
    }
}
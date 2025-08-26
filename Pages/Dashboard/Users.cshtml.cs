using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TwitchBotAnalytics.Models;
using TwitchBotAnalytics.Services;

namespace TwitchBotAnalytics.Pages.Dashboard
{
    public class UsersModel : PageModel
    {
        private readonly KpiService _kpiService;

        public UsersModel(KpiService kpiService)
        {
            _kpiService = kpiService;
        }

        [BindProperty]
        public string SearchTerm { get; set; } = string.Empty;

        public List<UserSearchResult> SearchResults { get; set; } = new();
        public UserDetailKpi? SelectedUser { get; set; }

        public async Task OnGetAsync(string? search, string? username)
        {
            if (!string.IsNullOrEmpty(search))
            {
                SearchTerm = search;
                SearchResults = await _kpiService.SearchUsersAsync(search);
            }

            if (!string.IsNullOrEmpty(username))
            {
                SelectedUser = await _kpiService.GetUserDetailAsync(username);
            }
        }

        public async Task<IActionResult> OnPostSearchAsync()
        {
            return RedirectToPage("/Dashboard/Users", new { search = SearchTerm });
        }
    }
}
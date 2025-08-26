using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TwitchBotAnalytics.Models;
using TwitchBotAnalytics.Services;
using System.Text;
using System.Text.Json;

namespace TwitchBotAnalytics.Pages.Dashboard
{
    public class ReportsModel : PageModel
    {
        private readonly KpiService _kpiService;

        public ReportsModel(KpiService kpiService)
        {
            _kpiService = kpiService;
        }

        public List<ReportTemplate> AvailableReports { get; set; } = new();
        public ReportSummary? GeneratedReport { get; set; }

        [BindProperty]
        public string? ReportType { get; set; }

        [BindProperty]
        public DateTime StartDate { get; set; } = DateTime.Now.AddDays(-30);

        [BindProperty]
        public DateTime EndDate { get; set; } = DateTime.Now;

        public void OnGet()
        {
            InitializeReportTemplates();
        }

        public async Task<IActionResult> OnPostGenerateReportAsync()
        {
            InitializeReportTemplates();

            try
            {
                Console.WriteLine($"=== REPORT GENERATION START ===");
                Console.WriteLine($"ReportType received: '{ReportType}' (Length: {ReportType?.Length ?? 0})");

                if (string.IsNullOrWhiteSpace(ReportType))
                {
                    Console.WriteLine("ERROR: ReportType is null, empty or whitespace");
                    ModelState.AddModelError("ReportType", "Please select a report type");
                    return Page();
                }

                // Validate report type exists
                var validTypes = new[] { "overview", "channels", "commands", "users", "games", "performance" };
                if (!validTypes.Contains(ReportType.ToLower()))
                {
                    Console.WriteLine($"ERROR: Invalid report type '{ReportType}'. Valid types: {string.Join(", ", validTypes)}");
                    ModelState.AddModelError("ReportType", "Invalid report type selected");
                    return Page();
                }

                Console.WriteLine($"Attempting to generate report...");
                GeneratedReport = await GenerateReportAsync(ReportType);
                Console.WriteLine("=== REPORT GENERATION SUCCESS ===");
                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== CRITICAL ERROR IN REPORT GENERATION ===");
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Error Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Don't let the app crash - return gracefully
                ModelState.AddModelError(string.Empty, "Unable to generate report. Please try again.");
                return Page();
            }
        }

        public async Task<IActionResult> OnPostExportCsvAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(ReportType))
                {
                    ModelState.AddModelError("ReportType", "Please select a report type");
                    return Page();
                }

                var csvData = await _kpiService.ExportToCsvAsync(ReportType);
                var fileName = $"TwitchBot_Report_{ReportType}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                return File(System.Text.Encoding.UTF8.GetBytes(csvData),
                           "text/csv", fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error exporting CSV: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Error exporting CSV: {ex.Message}");
                return Page();
            }
        }

        private void InitializeReportTemplates()
        {
            AvailableReports = new List<ReportTemplate>
            {
                new ReportTemplate
                {
                    Id = "overview",
                    Name = "Platform Overview",
                    Description = "Complete summary of all metrics and KPIs",
                    Icon = "fas fa-chart-line",
                    EstimatedTime = "2-3 minutes"
                },
                new ReportTemplate
                {
                    Id = "channels",
                    Name = "Channel Performance",
                    Description = "Detailed analysis of top performing channels",
                    Icon = "fas fa-broadcast-tower",
                    EstimatedTime = "1-2 minutes"
                },
                new ReportTemplate
                {
                    Id = "commands",
                    Name = "Bot Commands Analysis",
                    Description = "Usage patterns and performance of bot commands",
                    Icon = "fas fa-robot",
                    EstimatedTime = "1 minute"
                },
                new ReportTemplate
                {
                    Id = "users",
                    Name = "User Engagement",
                    Description = "User activity patterns and engagement metrics",
                    Icon = "fas fa-users",
                    EstimatedTime = "2 minutes"
                },
                new ReportTemplate
                {
                    Id = "games",
                    Name = "Game Categories",
                    Description = "Popular games and streaming trends",
                    Icon = "fas fa-gamepad",
                    EstimatedTime = "1 minute"
                },
                new ReportTemplate
                {
                    Id = "performance",
                    Name = "System Performance",
                    Description = "Bot performance metrics and technical analysis",
                    Icon = "fas fa-tachometer-alt",
                    EstimatedTime = "30 seconds"
                }
            };
        }

        private async Task<ReportSummary> GenerateReportAsync(string reportType)
        {
            try
            {
                Console.WriteLine($"Creating ReportSummary...");
                var summary = new ReportSummary
                {
                    ReportType = reportType,
                    GeneratedAt = DateTime.Now,
                    DateRange = $"{StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd}"
                };

                Console.WriteLine($"Processing report type: '{reportType.ToLower()}'");

                switch (reportType.ToLower().Trim())
                {
                    case "overview":
                        Console.WriteLine("Generating overview report...");
                        summary.Data = await GenerateOverviewReportAsync();
                        break;

                    case "channels":
                        Console.WriteLine("Generating channels report...");
                        var channels = await _kpiService.GetTopChannelsByEngagementAsync();
                        Console.WriteLine($"Retrieved {channels?.Count ?? 0} channels");
                        summary.Data = channels ?? new List<ChannelEngagementKpi>();
                        break;

                    case "commands":
                        Console.WriteLine("Generating commands report...");
                        var commands = await _kpiService.GetTopCommandsAsync();
                        Console.WriteLine($"Retrieved {commands?.Count ?? 0} commands");
                        summary.Data = commands ?? new List<CommandUsageKpi>();
                        break;

                    case "users":
                        Console.WriteLine("Generating users report...");
                        var users = await _kpiService.SearchUsersAsync("");
                        Console.WriteLine($"Retrieved {users?.Count ?? 0} users");
                        summary.Data = users ?? new List<UserSearchResult>();
                        break;

                    case "games":
                        Console.WriteLine("Generating games report...");
                        var games = await _kpiService.GetGamePopularityAsync();
                        Console.WriteLine($"Retrieved {games?.Count ?? 0} games");
                        summary.Data = games ?? new List<GamePopularityKpi>();
                        break;

                    case "performance":
                        Console.WriteLine("Generating performance report...");
                        var performance = await _kpiService.GetConnectionStatusAsync();
                        Console.WriteLine("Retrieved performance data");
                        summary.Data = performance ?? new Dictionary<string, object>();
                        break;

                    default:
                        Console.WriteLine($"UNHANDLED REPORT TYPE: '{reportType}'");
                        throw new ArgumentException($"Unsupported report type: {reportType}");
                }

                Console.WriteLine($"Report data generated successfully for {reportType}");
                return summary;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GenerateReportAsync: {ex.Message}");
                throw;
            }
        }

        private async Task<OverviewReportData> GenerateOverviewReportAsync()
        {
            try
            {
                Console.WriteLine("Getting channels data...");
                var channels = await _kpiService.GetTopChannelsByEngagementAsync() ?? new List<ChannelEngagementKpi>();

                Console.WriteLine("Getting commands data...");
                var commands = await _kpiService.GetTopCommandsAsync() ?? new List<CommandUsageKpi>();

                Console.WriteLine("Getting hourly activity data...");
                var hourlyActivity = await _kpiService.GetHourlyActivityAsync() ?? new List<HourlyActivityKpi>();

                var result = new OverviewReportData
                {
                    TotalChannels = channels.Count,
                    TotalMessages = channels.Sum(c => c.TotalMessages),
                    TotalUsers = channels.Sum(c => c.UniqueUsersCount),
                    TotalCommands = commands.Sum(c => c.UsageCount),
                    AvgSuccessRate = commands.Any() ? Math.Round(commands.Average(c => c.SuccessRate), 1) : 0,
                    PeakHour = hourlyActivity.OrderByDescending(h => h.MessageCount).FirstOrDefault()?.Hour ?? 0,
                    GeneratedAt = DateTime.Now
                };

                Console.WriteLine($"Overview report generated: {result.TotalChannels} channels, {result.TotalMessages} messages");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GenerateOverviewReportAsync: {ex.Message}");
                throw;
            }
        }


    }
}
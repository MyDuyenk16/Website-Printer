using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class ReportGenerationService : IReportGenerationService
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportGenerationService> _logger;

    public ReportGenerationService(
        IReportService reportService,
        ILogger<ReportGenerationService> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    public async Task GenerateMonthlyReportAsync()
    {
        var now = DateTime.UtcNow;
        var targetMonth = now.AddMonths(-1);
        
        _logger.LogInformation($"Auto-generating monthly report for {targetMonth.Year}-{targetMonth.Month:D2}");
        
        try
        {
            await _reportService.GenerateMonthlyReportAsync(targetMonth.Year, targetMonth.Month);
            _logger.LogInformation("Monthly report generated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate monthly report");
        }
    }

    public async Task GenerateYearlyReportAsync()
    {
        var now = DateTime.UtcNow;
        var targetYear = now.Year - 1;
        
        _logger.LogInformation($"Auto-generating yearly report for {targetYear}");
        
        try
        {
            await _reportService.GenerateYearlyReportAsync(targetYear);
            _logger.LogInformation("Yearly report generated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate yearly report");
        }
    }
}

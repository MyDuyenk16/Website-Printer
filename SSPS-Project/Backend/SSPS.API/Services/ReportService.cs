using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ReportService> _logger;

    public ReportService(
        ApplicationDbContext context,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ReportService> logger)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<StudentUsageSummary> GetStudentUsageSummaryAsync(
        DateTime? startDate,
        DateTime? endDate)
    {
        var userId = GetCurrentUserId();

        var query = _context.PrintJobs
            .Include(j => j.Printer)
            .Where(j => j.UserId == userId);

        if (startDate.HasValue)
        {
            query = query.Where(j => j.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(j => j.CreatedAt <= endDate.Value);
        }

        var jobs = await query.ToListAsync();

        var summary = new StudentUsageSummary
        {
            TotalPrintJobs = jobs.Count,
            TotalPagesPrinted = jobs.Sum(j => j.PagesConsumed),
            PagesByPaperSize = jobs
                .GroupBy(j => j.PaperSize.ToString())
                .ToDictionary(g => g.Key, g => g.Sum(j => j.PagesConsumed)),
            RecentJobs = jobs
                .OrderByDescending(j => j.CreatedAt)
                .Take(5)
                .Select(j => new PrintJobDto
                {
                    Id = j.Id,
                    FileName = j.FileName,
                    PrinterName = $"{j.Printer.Brand} {j.Printer.Model}",
                    PaperSize = j.PaperSize.ToString(),
                    PagesConsumed = j.PagesConsumed,
                    Status = j.Status.ToString(),
                    CreatedAt = j.CreatedAt
                }).ToList()
        };

        return summary;
    }

    public async Task<PagedResult<SystemReportDto>> GetSystemReportsAsync(
        string? reportType,
        int page,
        int pageSize)
    {
        var query = _context.SystemReports.AsQueryable();
        ReportType? typeFilter = null;

        if (!string.IsNullOrEmpty(reportType) && Enum.TryParse<ReportType>(reportType, true, out var t))
        {
            typeFilter = t;
            query = query.Where(r => r.ReportType == t);
        }

        var savedItems = await query
            .OrderByDescending(r => r.GeneratedAt)
            .Select(r => new SystemReportDto
            {
                Id = r.Id,
                ReportType = r.ReportType.ToString(),
                Period = r.Period,
                TotalPrintJobs = r.TotalPrintJobs,
                TotalPagesPrinted = r.TotalPagesPrinted,
                TotalRevenue = r.TotalRevenue,
                ReportData = r.ReportData,
                GeneratedAt = r.GeneratedAt
            })
            .ToListAsync();

        var now = DateTime.UtcNow;
        var resultItems = new List<SystemReportDto>();

        if (page == 1)
        {

            if (typeFilter == null || typeFilter == ReportType.Monthly)
            {
                var monthPeriod = $"{now.Year}-{now.Month:D2}";
                if (!savedItems.Any(r => r.Period == monthPeriod && r.ReportType == "Monthly"))
                {
                    var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
                    var monthJobs = await _context.PrintJobs.CountAsync(j => j.CreatedAt >= firstDayOfMonth);
                    var monthPages = await _context.PrintJobs.Where(j => j.CreatedAt >= firstDayOfMonth).SumAsync(j => (int?)j.PagesConsumed) ?? 0;
                    var monthRev = await _context.PagePurchases.Where(p => p.CreatedAt >= firstDayOfMonth && p.Status == PaymentStatus.Completed).SumAsync(p => (decimal?)p.AmountPaid) ?? 0;

                    if (monthJobs > 0 || monthRev > 0)
                    {
                        resultItems.Add(new SystemReportDto
                        {
                            Id = Guid.Empty, // Virtual ID
                            ReportType = "Monthly",
                            Period = $"{monthPeriod} (Hiện tại)",
                            TotalPrintJobs = monthJobs,
                            TotalPagesPrinted = monthPages,
                            TotalRevenue = monthRev,
                            GeneratedAt = now
                        });
                    }
                }
            }

            if (typeFilter == null || typeFilter == ReportType.Yearly)
            {
                var yearPeriod = now.Year.ToString();
                if (!savedItems.Any(r => r.Period == yearPeriod && r.ReportType == "Yearly"))
                {
                    var firstDayOfYear = new DateTime(now.Year, 1, 1);
                    var yearJobs = await _context.PrintJobs.CountAsync(j => j.CreatedAt >= firstDayOfYear);
                    var yearPages = await _context.PrintJobs.Where(j => j.CreatedAt >= firstDayOfYear).SumAsync(j => (int?)j.PagesConsumed) ?? 0;
                    var yearRev = await _context.PagePurchases.Where(p => p.CreatedAt >= firstDayOfYear && p.Status == PaymentStatus.Completed).SumAsync(p => (decimal?)p.AmountPaid) ?? 0;

                    if (yearJobs > 0 || yearRev > 0)
                    {
                        resultItems.Add(new SystemReportDto
                        {
                            Id = Guid.Empty, // Virtual ID
                            ReportType = "Yearly",
                            Period = $"{yearPeriod} (Hiện tại)",
                            TotalPrintJobs = yearJobs,
                            TotalPagesPrinted = yearPages,
                            TotalRevenue = yearRev,
                            GeneratedAt = now
                        });
                    }
                }
            }
        }

        resultItems.AddRange(savedItems);

        var pagedItems = resultItems
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<SystemReportDto>
        {
            Items = pagedItems,
            TotalCount = resultItems.Count,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<SystemReportDto> GetReportDetailAsync(Guid id)
    {
        var report = await _context.SystemReports.FindAsync(id);
        if (report == null)
        {
            throw new KeyNotFoundException("Không tìm thấy báo cáo");
        }

        return new SystemReportDto
        {
            Id = report.Id,
            ReportType = report.ReportType.ToString(),
            Period = report.Period,
            TotalPrintJobs = report.TotalPrintJobs,
            TotalPagesPrinted = report.TotalPagesPrinted,
            TotalRevenue = report.TotalRevenue,
            ReportData = report.ReportData,
            GeneratedAt = report.GeneratedAt
        };
    }

    public async Task<SystemReportDto> GenerateMonthlyReportAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var printJobs = await _context.PrintJobs
            .Where(j => j.CreatedAt >= startDate && j.CreatedAt <= endDate)
            .ToListAsync();

        var purchases = await _context.PagePurchases
            .Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate)
            .ToListAsync();

        var reportData = new
        {
            TotalPrintJobs = printJobs.Count,
            TotalPagesPrinted = printJobs.Sum(j => j.PagesConsumed),
            TotalPagesPurchased = purchases.Sum(p => p.PagesPurchased),
            TotalRevenue = purchases.Sum(p => p.AmountPaid),
            PrintJobsByStatus = printJobs.GroupBy(j => j.Status.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            TopPrinters = printJobs.GroupBy(j => j.PrinterId)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .Select(g => new { PrinterId = g.Key, JobCount = g.Count() })
                .ToList()
        };

        var report = new SystemReport
        {
            Id = Guid.NewGuid(),
            ReportType = ReportType.Monthly,
            Period = $"{year}-{month:D2}",
            TotalPrintJobs = printJobs.Count,
            TotalPagesPrinted = printJobs.Sum(j => j.PagesConsumed),
            TotalRevenue = purchases.Sum(p => p.AmountPaid),
            ReportData = System.Text.Json.JsonSerializer.Serialize(reportData),
            GeneratedAt = DateTime.UtcNow
        };

        _context.SystemReports.Add(report);
        await _context.SaveChangesAsync();

        return new SystemReportDto
        {
            Id = report.Id,
            ReportType = report.ReportType.ToString(),
            Period = report.Period,
            TotalPrintJobs = report.TotalPrintJobs,
            TotalPagesPrinted = report.TotalPagesPrinted,
            TotalRevenue = report.TotalRevenue,
            ReportData = report.ReportData,
            GeneratedAt = report.GeneratedAt
        };
    }

    public async Task<SystemReportDto> GenerateYearlyReportAsync(int year)
    {
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year, 12, 31);

        var printJobs = await _context.PrintJobs
            .Where(j => j.CreatedAt >= startDate && j.CreatedAt <= endDate)
            .ToListAsync();

        var purchases = await _context.PagePurchases
            .Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate)
            .ToListAsync();

        var reportData = new
        {
            TotalPrintJobs = printJobs.Count,
            TotalPagesPrinted = printJobs.Sum(j => j.PagesConsumed),
            TotalPagesPurchased = purchases.Sum(p => p.PagesPurchased),
            TotalRevenue = purchases.Sum(p => p.AmountPaid),
            MonthlyBreakdown = printJobs.GroupBy(j => j.CreatedAt.Month)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Month = g.Key,
                    PrintJobs = g.Count(),
                    PagesPrinted = g.Sum(j => j.PagesConsumed)
                })
                .ToList()
        };

        var report = new SystemReport
        {
            Id = Guid.NewGuid(),
            ReportType = ReportType.Yearly,
            Period = year.ToString(),
            TotalPrintJobs = printJobs.Count,
            TotalPagesPrinted = printJobs.Sum(j => j.PagesConsumed),
            TotalRevenue = purchases.Sum(p => p.AmountPaid),
            ReportData = System.Text.Json.JsonSerializer.Serialize(reportData),
            GeneratedAt = DateTime.UtcNow
        };

        _context.SystemReports.Add(report);
        await _context.SaveChangesAsync();

        return new SystemReportDto
        {
            Id = report.Id,
            ReportType = report.ReportType.ToString(),
            Period = report.Period,
            TotalPrintJobs = report.TotalPrintJobs,
            TotalPagesPrinted = report.TotalPagesPrinted,
            TotalRevenue = report.TotalRevenue,
            ReportData = report.ReportData,
            GeneratedAt = report.GeneratedAt
        };
    }

    public async Task<PagedResult<PrintJobDto>> GetGlobalPrintLogsAsync(
        DateTime? startDate,
        DateTime? endDate,
        Guid? printerId,
        string? studentId,
        int page,
        int pageSize)
    {
        var query = _context.PrintJobs
            .Include(j => j.Printer)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(j => j.CreatedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(j => j.CreatedAt <= endDate.Value);

        if (printerId.HasValue)
            query = query.Where(j => j.PrinterId == printerId.Value);

        if (!string.IsNullOrEmpty(studentId))
        {
            var userIds = await _context.Users
                .Where(u => u.StudentId.Contains(studentId))
                .Select(u => u.Id)
                .ToListAsync();
            
            if (userIds.Any())
            {
                query = query.Where(j => userIds.Contains(j.UserId));
            }
            else
            {

                return new PagedResult<PrintJobDto> { Page = page, PageSize = pageSize, TotalCount = 0 };
            }
        }

        var totalCount = await query.CountAsync();
        
        var items = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(j => new PrintJobDto
            {
                Id = j.Id,
                FileName = j.FileName,
                PrinterName = $"{j.Printer.Brand} {j.Printer.Model}",
                PaperSize = j.PaperSize.ToString(),
                PagesConsumed = j.PagesConsumed,
                Status = j.Status.ToString(),
                CreatedAt = j.CreatedAt,
                CompletedAt = j.CompletedAt
            })
            .ToListAsync();

        return new PagedResult<PrintJobDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var now = DateTime.UtcNow;
        var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
        var firstDayOfLastMonth = firstDayOfMonth.AddMonths(-1);
        var firstDayOfYear = new DateTime(now.Year, 1, 1);

        var totalJobsMonth = await _context.PrintJobs
            .CountAsync(j => j.CreatedAt >= firstDayOfMonth);

        var totalPagesMonth = await _context.PrintJobs
            .Where(j => j.CreatedAt >= firstDayOfMonth)
            .SumAsync(j => (int?)j.PagesConsumed) ?? 0;

        var currentMonthPurchases = await _context.PagePurchases
            .Where(p => p.CreatedAt >= firstDayOfMonth && p.Status == PaymentStatus.Completed)
            .ToListAsync();

        var estimatedRevenue = currentMonthPurchases.Sum(p => p.AmountPaid);

        var revenueByMethod = currentMonthPurchases
            .GroupBy(p => p.PaymentMethod)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.AmountPaid));

        var totalRevenueYear = await _context.PagePurchases
            .Where(p => p.CreatedAt >= firstDayOfYear && p.Status == PaymentStatus.Completed)
            .SumAsync(p => (decimal?)p.AmountPaid) ?? 0;

        var previousMonthRevenue = await _context.PagePurchases
            .Where(p => p.CreatedAt >= firstDayOfLastMonth && p.CreatedAt < firstDayOfMonth && p.Status == PaymentStatus.Completed)
            .SumAsync(p => (decimal?)p.AmountPaid) ?? 0;

        var totalPrinters = await _context.Printers.CountAsync();
        var activePrinters = await _context.Printers.CountAsync(p => p.Status == PrinterStatus.Enabled);

        var priceConfig = await _context.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == "price_per_page");
        decimal pricePerPage = 500; // Default
        if (priceConfig != null && decimal.TryParse(priceConfig.ConfigValue, out var parsedPrice))
        {
            pricePerPage = parsedPrice;
        }
        var printingValue = totalPagesMonth * pricePerPage;

        return new DashboardStatsDto
        {
            TotalJobsMonth = totalJobsMonth,
            TotalPagesMonth = totalPagesMonth,
            EstimatedRevenue = estimatedRevenue,
            TotalPrinters = totalPrinters,
            ActivePrinters = activePrinters,
            RevenueByMethod = revenueByMethod,
            TotalRevenueYear = totalRevenueYear,
            PreviousMonthRevenue = previousMonthRevenue,
            PrintingValue = printingValue
        };
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {

        }

        if (string.IsNullOrEmpty(userIdClaim)) return Guid.Empty;
        return Guid.Parse(userIdClaim);
    }
}

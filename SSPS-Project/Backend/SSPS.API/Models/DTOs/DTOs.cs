using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class LoginRequest
{
    public string StudentId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string StudentId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class SimpleResetPasswordRequest
{
    public string StudentId { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}



public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = null!;
}

public class UserDto
{
    public Guid Id { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int PageBalance { get; set; }
}

public class PrinterDto
{
    public Guid Id { get; set; }
    public string PrinterCode { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int QueueCount { get; set; }
    public bool SupportsA3 { get; set; }
    public bool SupportsColor { get; set; }
}

public class PrintJobRequest
{
    public Guid PrinterId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string PaperSize { get; set; } = "A4"; // A4 or A3
    public string? PagesToPrint { get; set; } // e.g. "1-5,8,11-13"
    public int PageCount { get; set; } // Total pages to print
    public bool Duplex { get; set; } // true = 2-sided, false = 1-sided
    public int Copies { get; set; } = 1;
}

public class PrintJobDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? FilePath { get; set; }
    public string PrinterName { get; set; } = string.Empty;
    public string PaperSize { get; set; } = string.Empty;
    public string? PagesToPrint { get; set; }
    public int Copies { get; set; }
    public bool Duplex { get; set; }
    public int PagesConsumed { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class PagePurchaseRequest
{
    public int PageCount { get; set; }
    public string? PaymentMethod { get; set; } = "SIUPay";
}

public class PagePurchaseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PurchasedAt { get; set; }
}

public class SystemConfigDto
{
    public Guid Id { get; set; }
    public string ConfigKey { get; set; } = string.Empty;
    public string ConfigValue { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class ConfigUpdateRequest
{
    public string Value { get; set; } = string.Empty;
}

public class SystemReportDto
{
    public Guid Id { get; set; }
    public string ReportType { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public int? TotalPrintJobs { get; set; }
    public int? TotalPagesPrinted { get; set; }
    public decimal? TotalRevenue { get; set; }
    public string? ReportData { get; set; }
    public DateTime GeneratedAt { get; set; }
}

public class StudentUsageSummary
{
    public int TotalPrintJobs { get; set; }
    public int TotalPagesPrinted { get; set; }
    public Dictionary<string, int> PagesByPaperSize { get; set; } = new();
    public List<PrintJobDto> RecentJobs { get; set; } = new();
}

public class DashboardStatsDto
{
    public int TotalJobsMonth { get; set; }
    public int TotalPagesMonth { get; set; }
    public decimal EstimatedRevenue { get; set; }
    public int TotalPrinters { get; set; }
    public int ActivePrinters { get; set; }
    

    public Dictionary<string, decimal> RevenueByMethod { get; set; } = new();
    public decimal TotalRevenueYear { get; set; }
    public decimal PreviousMonthRevenue { get; set; }
    public decimal PrintingValue { get; set; } // Pages * PagePrice
}

public class ActivityLogDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string? UserName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UploadResult
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public int PageCount { get; set; }
    public DateTime UploadedAt { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }

    public ApiResponse() {}

    public ApiResponse(bool success, string? message = null, T? data = default)
    {
        Success = success;
        Message = message;
        Data = data;
    }
}

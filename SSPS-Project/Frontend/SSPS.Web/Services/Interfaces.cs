using SSPS.Web.Models;

namespace SSPS.Web.Services;

public interface IAuthService
{
    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
    Task<ApiResponse<UserDto>> RegisterAsync(RegisterRequest request);
    Task LogoutAsync();
    Task<ApiResponse<UserDto>> GetCurrentUserAsync(bool forceRefresh = false);
    Task<bool> IsAuthenticatedAsync();
    Task<ApiResponse<object>> SimpleResetPasswordAsync(SimpleResetPasswordRequest request);
    Task InitializeAsync();
    event Action? OnUserChanged;
}

public interface IPrintService
{
    Task<ApiResponse<UploadResult>> UploadFileAsync(Stream fileStream, string fileName);
    Task<ApiResponse<List<PrinterDto>>> GetAvailablePrintersAsync();
    Task<ApiResponse<PrintJobDto>> SubmitPrintJobAsync(PrintJobRequest request);
    Task<ApiResponse<PagedResult<PrintJobDto>>> GetPrintHistoryAsync(
        int page = 1,
        int pageSize = 10);
}

public interface IPageService
{
    Task<ApiResponse<int>> GetPageBalanceAsync();
    Task<ApiResponse<PagePurchaseDto>> PurchasePagesAsync(PagePurchaseRequest request);
    Task<ApiResponse<PagedResult<PagePurchaseDto>>> GetPurchaseHistoryAsync(
        int page = 1,
        int pageSize = 10);
        
    Task<ApiResponse<PagedResult<PagePurchaseDto>>> GetAllPurchasesAsync(
        string? status = null,
        int page = 1,
        int pageSize = 10);

    Task<ApiResponse<object>> ProcessPurchaseRequestAsync(Guid purchaseId, bool approved);
}

public interface IPrinterManagementService
{
    Task<ApiResponse<List<PrinterDto>>> GetAllPrintersAsync();
    Task<ApiResponse<PrinterDto>> AddPrinterAsync(PrinterDto printer);
    Task<ApiResponse<PrinterDto>> UpdatePrinterAsync(Guid id, PrinterDto printer);
    Task<ApiResponse<object>> DeletePrinterAsync(Guid id);
}

public interface IConfigService
{
    Task<ApiResponse<List<SystemConfigDto>>> GetAllConfigsAsync();
    Task<ApiResponse<SystemConfigDto>> UpdateConfigAsync(string key, string value);
}

public interface IReportService
{
    Task<ApiResponse<StudentUsageSummary>> GetStudentUsageSummaryAsync(
        DateTime? startDate = null,
        DateTime? endDate = null);
        
    Task<ApiResponse<PagedResult<SystemReportDto>>> GetSystemReportsAsync(
        string? reportType = null,
        int page = 1,
        int pageSize = 10);
        
    Task<ApiResponse<PagedResult<PrintJobDto>>> GetGlobalPrintLogsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        Guid? printerId = null,
        string? studentId = null,
        int page = 1,
        int pageSize = 10);

    Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync();
}

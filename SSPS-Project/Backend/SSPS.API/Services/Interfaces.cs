namespace SSPS.API.Services;

public interface IAuthService
{

    Task<LoginResponse> LoginAsync(LoginRequest request);

    Task<UserDto> RegisterAsync(RegisterRequest request);
    

    Task LogoutAsync();
    

    Task<UserDto> GetCurrentUserAsync();

    Task SimpleResetPasswordAsync(SimpleResetPasswordRequest request);
}

public interface IPrintService
{

    Task<UploadResult> UploadDocumentAsync(IFormFile file);
    

    Task<List<PrinterDto>> GetAvailablePrintersAsync();
    

    Task<PrintJobDto> SubmitPrintJobAsync(PrintJobRequest request);
    

    Task<PagedResult<PrintJobDto>> GetPrintHistoryAsync(
        DateTime? startDate, 
        DateTime? endDate, 
        int page, 
        int pageSize);
    

    Task<PrintJobDto> GetPrintJobDetailAsync(Guid id);
    

    Task<int> CalculatePagesConsumedAsync(string paperSize, int pages, int copies);

    Task ProcessPrintJobAsync(Guid jobId);
}

public interface IPageService
{

    Task<int> GetPageBalanceAsync();
    

    Task<PagePurchaseDto> PurchasePagesAsync(PagePurchaseRequest request);
    

    Task<PagedResult<PagePurchaseDto>> GetPurchaseHistoryAsync(int page, int pageSize);
    

    Task<bool> DeductPagesAsync(Guid userId, int pages);
    

    Task<bool> AddPagesAsync(Guid userId, int pages);

    Task<PagedResult<PagePurchaseDto>> GetAllPurchasesAsync(SSPS.API.Models.Entities.PaymentStatus? status, int page, int pageSize);

    Task<bool> ProcessPurchaseRequestAsync(Guid purchaseId, bool approved);
}

public interface IPrinterManagementService
{

    Task<List<PrinterDto>> GetAllPrintersAsync();
    

    Task<PrinterDto> AddPrinterAsync(PrinterDto printer);
    

    Task<PrinterDto> UpdatePrinterAsync(Guid id, PrinterDto printer);
    

    Task<PrinterDto> UpdatePrinterStatusAsync(Guid id, string status);
    

    Task DeletePrinterAsync(Guid id);
}

public interface IConfigService
{

    Task<List<SystemConfigDto>> GetAllConfigsAsync();
    

    Task<SystemConfigDto?> GetConfigByKeyAsync(string key);
    

    Task<SystemConfigDto> UpdateConfigAsync(string key, string value);

    Task<string?> GetConfigValueAsync(string key);

    Task<int> GetDefaultPagesPerSemesterAsync();
    Task<List<string>> GetAllowedFileTypesAsync();
    Task<decimal> GetPricePerPageAsync();
}

public interface IReportService
{

    Task<StudentUsageSummary> GetStudentUsageSummaryAsync(
        DateTime? startDate, 
        DateTime? endDate);
    

    Task<PagedResult<SystemReportDto>> GetSystemReportsAsync(
        string? reportType, 
        int page, 
        int pageSize);
    

    Task<SystemReportDto> GetReportDetailAsync(Guid id);

    Task<SystemReportDto> GenerateMonthlyReportAsync(int year, int month);

    Task<SystemReportDto> GenerateYearlyReportAsync(int year);

    Task<PagedResult<PrintJobDto>> GetGlobalPrintLogsAsync(
        DateTime? startDate,
        DateTime? endDate,
        Guid? printerId,
        string? studentId,
        int page,
        int pageSize);

    Task<DashboardStatsDto> GetDashboardStatsAsync();
}

public interface ILogService
{

    Task<PagedResult<ActivityLogDto>> GetActivityLogsAsync(
        Guid? userId,
        Guid? printerId,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize);
    

    Task LogActivityAsync(
        Guid? userId,
        string action,
        string? entityType = null,
        Guid? entityId = null,
        object? details = null,
        string? ipAddress = null);
}

public interface IPageAllocationService
{
    Task AllocatePagesAsync();
}

public interface IReportGenerationService
{
    Task GenerateMonthlyReportAsync();
    Task GenerateYearlyReportAsync();
}

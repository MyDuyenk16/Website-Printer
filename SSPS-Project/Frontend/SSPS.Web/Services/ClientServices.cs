using System.Net.Http.Json;
using SSPS.Web.Models;

namespace SSPS.Web.Services;

public class PrintService : IPrintService
{
    private readonly HttpClient _http;
    public PrintService(HttpClient http) => _http = http;

    public async Task<ApiResponse<UploadResult>> UploadFileAsync(Stream fileStream, string fileName)
    {
        var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(fileStream);
        content.Add(fileContent, "file", fileName);
        
        var response = await _http.PostAsync("api/student/print/upload", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            try 
            {
                return System.Text.Json.JsonSerializer.Deserialize<ApiResponse<UploadResult>>(errorContent, 
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new ApiResponse<UploadResult> { Success = false, Message = $"Upload failed: {response.StatusCode}" };
            }
            catch
            {
                return new ApiResponse<UploadResult> 
                { 
                    Success = false, 
                    Message = $"Upload failed ({response.StatusCode}): {errorContent}" 
                };
            }
        }

        return await response.Content.ReadFromJsonAsync<ApiResponse<UploadResult>>() 
               ?? new ApiResponse<UploadResult> { Success = false, Message = "Upload failed" };
    }

    public async Task<ApiResponse<List<PrinterDto>>> GetAvailablePrintersAsync()
    {
        return await _http.GetFromJsonAsync<ApiResponse<List<PrinterDto>>>("api/student/printers")
               ?? new ApiResponse<List<PrinterDto>> { Success = false, Message = "Failed to load printers" };
    }

    public async Task<ApiResponse<PrintJobDto>> SubmitPrintJobAsync(PrintJobRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/student/print/submit", request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<PrintJobDto>>()
               ?? new ApiResponse<PrintJobDto> { Success = false, Message = "Submit failed" };
    }

    public async Task<ApiResponse<PagedResult<PrintJobDto>>> GetPrintHistoryAsync(int page = 1, int pageSize = 10)
    {
        return await _http.GetFromJsonAsync<ApiResponse<PagedResult<PrintJobDto>>>($"api/student/print/history?page={page}&pageSize={pageSize}")
               ?? new ApiResponse<PagedResult<PrintJobDto>> { Success = false, Message = "Failed to load history" };
    }
}

public class PageService : IPageService
{
    private readonly HttpClient _http;
    public PageService(HttpClient http) => _http = http;

    public async Task<ApiResponse<int>> GetPageBalanceAsync()
    {
        return await _http.GetFromJsonAsync<ApiResponse<int>>("api/student/pages/balance")
               ?? new ApiResponse<int> { Success = false, Message = "Failed to load balance" };
    }

    public async Task<ApiResponse<PagePurchaseDto>> PurchasePagesAsync(PagePurchaseRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/student/pages/purchase", request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<PagePurchaseDto>>()
               ?? new ApiResponse<PagePurchaseDto> { Success = false, Message = "Purchase failed" };
    }

    public async Task<ApiResponse<PagedResult<PagePurchaseDto>>> GetPurchaseHistoryAsync(int page = 1, int pageSize = 10)
    {
        return await _http.GetFromJsonAsync<ApiResponse<PagedResult<PagePurchaseDto>>>($"api/student/pages/transactions?page={page}&pageSize={pageSize}")
               ?? new ApiResponse<PagedResult<PagePurchaseDto>> { Success = false, Message = "Failed to load purchase history" };
    }

    public async Task<ApiResponse<PagedResult<PagePurchaseDto>>> GetAllPurchasesAsync(string? status = null, int page = 1, int pageSize = 10)
    {
        var query = $"page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(status)) query += $"&status={status}";

        return await _http.GetFromJsonAsync<ApiResponse<PagedResult<PagePurchaseDto>>>($"api/spso/purchases?{query}")
               ?? new ApiResponse<PagedResult<PagePurchaseDto>> { Success = false, Message = "Failed to load purchases" };
    }

    public async Task<ApiResponse<object>> ProcessPurchaseRequestAsync(Guid purchaseId, bool approved)
    {
        var response = await _http.PostAsync($"api/spso/purchases/{purchaseId}/process?approved={approved}", null);
        return await response.Content.ReadFromJsonAsync<ApiResponse<object>>()
               ?? new ApiResponse<object> { Success = false, Message = "Failed to process request" };
    }
}

public class PrinterManagementService : IPrinterManagementService
{
    private readonly HttpClient _http;
    public PrinterManagementService(HttpClient http) => _http = http;

    public async Task<ApiResponse<List<PrinterDto>>> GetAllPrintersAsync()
    {
        return await _http.GetFromJsonAsync<ApiResponse<List<PrinterDto>>>("api/spso/printers")
               ?? new ApiResponse<List<PrinterDto>> { Success = false, Message = "Failed to load printers" };
    }

    public async Task<ApiResponse<PrinterDto>> AddPrinterAsync(PrinterDto printer)
    {
        var response = await _http.PostAsJsonAsync("api/spso/printers", printer);
        return await response.Content.ReadFromJsonAsync<ApiResponse<PrinterDto>>()
               ?? new ApiResponse<PrinterDto> { Success = false, Message = "Add printer failed" };
    }

    public async Task<ApiResponse<PrinterDto>> UpdatePrinterAsync(Guid id, PrinterDto printer)
    {
        var response = await _http.PutAsJsonAsync($"api/spso/printers/{id}", printer);
        return await response.Content.ReadFromJsonAsync<ApiResponse<PrinterDto>>()
               ?? new ApiResponse<PrinterDto> { Success = false, Message = "Update printer failed" };
    }

    public async Task<ApiResponse<object>> DeletePrinterAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/spso/printers/{id}");
        return await response.Content.ReadFromJsonAsync<ApiResponse<object>>()
               ?? new ApiResponse<object> { Success = false, Message = "Delete printer failed" };
    }
}

public class ConfigService : IConfigService
{
    private readonly HttpClient _http;
    public ConfigService(HttpClient http) => _http = http;

    public async Task<ApiResponse<List<SystemConfigDto>>> GetAllConfigsAsync()
    {
        return await _http.GetFromJsonAsync<ApiResponse<List<SystemConfigDto>>>("api/spso/config")
               ?? new ApiResponse<List<SystemConfigDto>> { Success = false, Message = "Failed to load config" };
    }

    public async Task<ApiResponse<SystemConfigDto>> UpdateConfigAsync(string key, string value)
    {
        var response = await _http.PutAsJsonAsync($"api/spso/config/{key}", new ConfigUpdateRequest { Value = value });
        return await response.Content.ReadFromJsonAsync<ApiResponse<SystemConfigDto>>()
               ?? new ApiResponse<SystemConfigDto> { Success = false, Message = "Update config failed" };
    }
}

public class ReportService : IReportService
{
    private readonly HttpClient _http;
    public ReportService(HttpClient http) => _http = http;

    public async Task<ApiResponse<StudentUsageSummary>> GetStudentUsageSummaryAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = "";
        if (startDate.HasValue) query += $"?startDate={startDate.Value:yyyy-MM-dd}";
        if (endDate.HasValue) query += $"{(string.IsNullOrEmpty(query) ? "?" : "&")}endDate={endDate.Value:yyyy-MM-dd}";

        return await _http.GetFromJsonAsync<ApiResponse<StudentUsageSummary>>($"api/student/reports/summary{query}")
               ?? new ApiResponse<StudentUsageSummary> { Success = false, Message = "Failed to load summary" };
    }

    public async Task<ApiResponse<PagedResult<SystemReportDto>>> GetSystemReportsAsync(string? reportType = null, int page = 1, int pageSize = 10)
    {
        var query = $"page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(reportType)) query += $"&reportType={reportType}";

        return await _http.GetFromJsonAsync<ApiResponse<PagedResult<SystemReportDto>>>($"api/spso/reports?{query}")
               ?? new ApiResponse<PagedResult<SystemReportDto>> { Success = false, Message = "Failed to load reports" };
    }

    public async Task<ApiResponse<PagedResult<PrintJobDto>>> GetGlobalPrintLogsAsync(
        DateTime? startDate = null, DateTime? endDate = null, Guid? printerId = null, string? studentId = null, int page = 1, int pageSize = 10)
    {
        var query = $"page={page}&pageSize={pageSize}";
        if (startDate.HasValue) query += $"&startDate={startDate.Value:yyyy-MM-dd}";
        if (endDate.HasValue) query += $"&endDate={endDate.Value:yyyy-MM-dd}";
        if (printerId.HasValue) query += $"&printerId={printerId}";
        if (!string.IsNullOrEmpty(studentId)) query += $"&studentId={studentId}";

        return await _http.GetFromJsonAsync<ApiResponse<PagedResult<PrintJobDto>>>($"api/spso/print-logs?{query}")
               ?? new ApiResponse<PagedResult<PrintJobDto>> { Success = false, Message = "Failed to load print logs" };
    }

    public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync()
    {
        return await _http.GetFromJsonAsync<ApiResponse<DashboardStatsDto>>("api/spso/stats")
               ?? new ApiResponse<DashboardStatsDto> { Success = false, Message = "Failed to load dashboard stats" };
    }

}

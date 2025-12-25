using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSPS.API.Models.Entities;
using SSPS.API.Services;

namespace SSPS.API.Controllers;

[ApiController]
[Route("api/spso")]
[Authorize(Roles = "SPSO")]
public class SPSOController : ControllerBase
{
    private readonly IPrinterManagementService _printerService;
    private readonly IConfigService _configService;
    private readonly ILogService _logService;
    private readonly IReportService _reportService;
    private readonly IPageService _pageService;
    private readonly ILogger<SPSOController> _logger;
    
    public SPSOController(
        IPrinterManagementService printerService,
        IConfigService configService,
        ILogService logService,
        IReportService reportService,
        IPageService pageService,
        ILogger<SPSOController> logger)
    {
        _printerService = printerService;
        _configService = configService;
        _logService = logService;
        _reportService = reportService;
        _pageService = pageService;
        _logger = logger;
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(ApiResponse<DashboardStatsDto>), 200)]
    public async Task<IActionResult> GetDashboardStats()
    {
        try
        {
            var stats = await _reportService.GetDashboardStatsAsync();
            
            return Ok(new ApiResponse<DashboardStatsDto>
            {
                Success = true,
                Data = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get dashboard stats failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy thống kê dashboard",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("printers")]
    [ProducesResponseType(typeof(ApiResponse<List<PrinterDto>>), 200)]
    public async Task<IActionResult> GetAllPrinters()
    {
        try
        {
            var printers = await _printerService.GetAllPrintersAsync();
            
            return Ok(new ApiResponse<List<PrinterDto>>
            {
                Success = true,
                Data = printers,
                Message = $"Tìm thấy {printers.Count} máy in"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get all printers failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy danh sách máy in",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("printers")]
    [ProducesResponseType(typeof(ApiResponse<PrinterDto>), 201)]
    public async Task<IActionResult> AddPrinter([FromBody] PrinterDto printer)
    {
        try
        {
            var result = await _printerService.AddPrinterAsync(printer);
            
            return CreatedAtAction(
                nameof(GetAllPrinters),
                new { id = result.Id },
                new ApiResponse<PrinterDto>
                {
                    Success = true,
                    Data = result,
                    Message = "Thêm máy in thành công"
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add printer failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Thêm máy in thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpPut("printers/{id}")]
    [ProducesResponseType(typeof(ApiResponse<PrinterDto>), 200)]
    public async Task<IActionResult> UpdatePrinter(Guid id, [FromBody] PrinterDto printer)
    {
        try
        {
            var result = await _printerService.UpdatePrinterAsync(id, printer);
            
            return Ok(new ApiResponse<PrinterDto>
            {
                Success = true,
                Data = result,
                Message = "Cập nhật máy in thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update printer failed for ID: {Id}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Cập nhật máy in thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpPatch("printers/{id}/status")]
    [ProducesResponseType(typeof(ApiResponse<PrinterDto>), 200)]
    public async Task<IActionResult> UpdatePrinterStatus(
        Guid id,
        [FromBody] PrinterStatusRequest request)
    {
        try
        {
            var result = await _printerService.UpdatePrinterStatusAsync(id, request.Status);
            
            return Ok(new ApiResponse<PrinterDto>
            {
                Success = true,
                Data = result,
                Message = $"Máy in đã được {(request.Status == "Enabled" ? "bật" : "tắt")}"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update printer status failed for ID: {Id}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Cập nhật trạng thái thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpDelete("printers/{id}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> DeletePrinter(Guid id)
    {
        try
        {
            await _printerService.DeletePrinterAsync(id);
            
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete printer failed for ID: {Id}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Xóa máy in thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    

    [HttpGet("config")]
    [ProducesResponseType(typeof(ApiResponse<List<SystemConfigDto>>), 200)]
    public async Task<IActionResult> GetAllConfigs()
    {
        try
        {
            var configs = await _configService.GetAllConfigsAsync();
            
            return Ok(new ApiResponse<List<SystemConfigDto>>
            {
                Success = true,
                Data = configs
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get all configs failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy cấu hình",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpPut("config/{key}")]
    [ProducesResponseType(typeof(ApiResponse<SystemConfigDto>), 200)]
    public async Task<IActionResult> UpdateConfig(
        string key,
        [FromBody] ConfigUpdateRequest request)
    {
        try
        {
            var result = await _configService.UpdateConfigAsync(key, request.Value);
            
            return Ok(new ApiResponse<SystemConfigDto>
            {
                Success = true,
                Data = result,
                Message = "Cập nhật cấu hình thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update config failed for key: {Key}", key);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Cập nhật cấu hình thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    

    [HttpGet("logs")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ActivityLogDto>>), 200)]
    public async Task<IActionResult> GetActivityLogs(
        [FromQuery] Guid? userId,
        [FromQuery] Guid? printerId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var logs = await _logService.GetActivityLogsAsync(
                userId, printerId, startDate, endDate, page, pageSize);
            
            return Ok(new ApiResponse<PagedResult<ActivityLogDto>>
            {
                Success = true,
                Data = logs
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get activity logs failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy nhật ký",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpGet("reports")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<SystemReportDto>>), 200)]
    public async Task<IActionResult> GetSystemReports(
        [FromQuery] string? reportType,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var reports = await _reportService.GetSystemReportsAsync(reportType, page, pageSize);
            
            return Ok(new ApiResponse<PagedResult<SystemReportDto>>
            {
                Success = true,
                Data = reports
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get system reports failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy báo cáo",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpGet("reports/{id}")]
    [ProducesResponseType(typeof(ApiResponse<SystemReportDto>), 200)]
    public async Task<IActionResult> GetReportDetail(Guid id)
    {
        try
        {
            var report = await _reportService.GetReportDetailAsync(id);
            
            return Ok(new ApiResponse<SystemReportDto>
            {
                Success = true,
                Data = report
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get report detail failed for ID: {Id}", id);
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Không tìm thấy báo cáo",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("reports/generate")]
    [ProducesResponseType(typeof(ApiResponse<SystemReportDto>), 200)]
    public async Task<IActionResult> GenerateReport(
        [FromQuery] string type,
        [FromQuery] int year,
        [FromQuery] int? month)
    {
        try
        {
            SystemReportDto result;
            if (type.Equals("Monthly", StringComparison.OrdinalIgnoreCase))
            {
                if (!month.HasValue) 
                    return BadRequest(new ApiResponse<object> { Success = false, Message = "Báo cáo tháng yêu cầu thông tin tháng" });
                
                result = await _reportService.GenerateMonthlyReportAsync(year, month.Value);
            }
            else
            {
                result = await _reportService.GenerateYearlyReportAsync(year);
            }
            
            return Ok(new ApiResponse<SystemReportDto>
            {
                Success = true,
                Data = result,
                Message = $"Đã tạo báo cáo {type} cho {year}{(month.HasValue ? "-" + month.Value.ToString("D2") : "")}"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Generate report failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể tạo báo cáo",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("print-logs")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PrintJobDto>>), 200)]
    public async Task<IActionResult> GetGlobalPrintLogs(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] Guid? printerId,
        [FromQuery] string? studentId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var result = await _reportService.GetGlobalPrintLogsAsync(
                startDate, endDate, printerId, studentId, page, pageSize);
            
            return Ok(new ApiResponse<PagedResult<PrintJobDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get global print logs failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy nhật ký in ấn",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("purchases")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PagePurchaseDto>>), 200)]
    public async Task<IActionResult> GetPurchases(
        [FromQuery] PaymentStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var result = await _pageService.GetAllPurchasesAsync(status, page, pageSize);
            return Ok(new ApiResponse<PagedResult<PagePurchaseDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get purchases failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy danh sách giao dịch",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("purchases/{id}/process")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> ProcessPurchase(Guid id, [FromQuery] bool approved)
    {
        try
        {
            var result = await _pageService.ProcessPurchaseRequestAsync(id, approved);
            if (result)
            {
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = approved ? "Duyệt thành công" : "Từ chối thành công"
                });
            }
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể xử lý giao dịch. Có thể giao dịch không tồn tại hoặc đã được xử lý."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Process purchase failed for ID: {Id}", id);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Lỗi khi xử lý giao dịch",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}

public class PrinterStatusRequest
{
    public string Status { get; set; } = string.Empty;
}

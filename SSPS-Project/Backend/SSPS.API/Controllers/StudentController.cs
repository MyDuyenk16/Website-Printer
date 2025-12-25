using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSPS.API.Services;

namespace SSPS.API.Controllers;

[ApiController]
[Route("api/student")]
[Authorize(Roles = "Student")]
public class StudentController : ControllerBase
{
    private readonly IPrintService _printService;
    private readonly IPageService _pageService;
    private readonly IReportService _reportService;
    private readonly ILogger<StudentController> _logger;
    
    public StudentController(
        IPrintService printService,
        IPageService pageService,
        IReportService reportService,
        ILogger<StudentController> logger)
    {
        _printService = printService;
        _pageService = pageService;
        _reportService = reportService;
        _logger = logger;
    }
    

    

    [HttpPost("print/upload")]
    [ProducesResponseType(typeof(ApiResponse<UploadResult>), 200)]
    public async Task<IActionResult> UploadDocument(IFormFile file)
    {
        try
        {
            var result = await _printService.UploadDocumentAsync(file);
            
            return Ok(new ApiResponse<UploadResult>
            {
                Success = true,
                Data = result,
                Message = "Upload thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload document failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Upload thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpGet("printers")]
    [ProducesResponseType(typeof(ApiResponse<List<PrinterDto>>), 200)]
    public async Task<IActionResult> GetAvailablePrinters()
    {
        try
        {
            var printers = await _printService.GetAvailablePrintersAsync();
            
            return Ok(new ApiResponse<List<PrinterDto>>
            {
                Success = true,
                Data = printers,
                Message = $"Tìm thấy {printers.Count} máy in"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get printers failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy danh sách máy in",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpPost("print/submit")]
    [ProducesResponseType(typeof(ApiResponse<PrintJobDto>), 200)]
    public async Task<IActionResult> SubmitPrintJob([FromBody] PrintJobRequest request)
    {
        try
        {
            var result = await _printService.SubmitPrintJobAsync(request);
            
            return Ok(new ApiResponse<PrintJobDto>
            {
                Success = true,
                Data = result,
                Message = "Gửi yêu cầu in thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Submit print job failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Gửi yêu cầu in thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpGet("print/history")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PrintJobDto>>), 200)]
    public async Task<IActionResult> GetPrintHistory(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var history = await _printService.GetPrintHistoryAsync(
                startDate, endDate, page, pageSize);
            
            return Ok(new ApiResponse<PagedResult<PrintJobDto>>
            {
                Success = true,
                Data = history
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get print history failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy lịch sử in",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpGet("print/history/{id}")]
    [ProducesResponseType(typeof(ApiResponse<PrintJobDto>), 200)]
    public async Task<IActionResult> GetPrintJobDetail(Guid id)
    {
        try
        {
            var job = await _printService.GetPrintJobDetailAsync(id);
            
            return Ok(new ApiResponse<PrintJobDto>
            {
                Success = true,
                Data = job
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get print job detail failed for ID: {Id}", id);
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Không tìm thấy công việc in",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    

    [HttpGet("pages/balance")]
    [ProducesResponseType(typeof(ApiResponse<int>), 200)]
    public async Task<IActionResult> GetPageBalance()
    {
        try
        {
            var balance = await _pageService.GetPageBalanceAsync();
            
            return Ok(new ApiResponse<int>
            {
                Success = true,
                Data = balance,
                Message = $"Số dư hiện tại: {balance} trang"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get page balance failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy số dư trang",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpPost("pages/purchase")]
    [ProducesResponseType(typeof(ApiResponse<PagePurchaseDto>), 200)]
    public async Task<IActionResult> PurchasePages([FromBody] PagePurchaseRequest request)
    {
        try
        {
            var result = await _pageService.PurchasePagesAsync(request);
            
            return Ok(new ApiResponse<PagePurchaseDto>
            {
                Success = true,
                Data = result,
                Message = "Mua trang thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Purchase pages failed for request: {@Request}", request);
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = $"Mua trang thất bại: {ex.Message}",
                Errors = new List<string> { ex.ToString() }
            });
        }
    }
    

    [HttpGet("pages/transactions")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PagePurchaseDto>>), 200)]
    public async Task<IActionResult> GetPurchaseHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var transactions = await _pageService.GetPurchaseHistoryAsync(page, pageSize);
            
            return Ok(new ApiResponse<PagedResult<PagePurchaseDto>>
            {
                Success = true,
                Data = transactions
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get purchase history failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy lịch sử mua trang",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    

    [HttpGet("reports/summary")]
    [ProducesResponseType(typeof(ApiResponse<StudentUsageSummary>), 200)]
    public async Task<IActionResult> GetUsageSummary(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        try
        {
            var summary = await _reportService.GetStudentUsageSummaryAsync(startDate, endDate);
            
            return Ok(new ApiResponse<StudentUsageSummary>
            {
                Success = true,
                Data = summary
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get usage summary failed");
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy báo cáo",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}

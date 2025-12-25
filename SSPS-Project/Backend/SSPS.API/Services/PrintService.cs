using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;
using Hangfire;

namespace SSPS.API.Services;

public class PrintService : IPrintService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<PrintService> _logger;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public PrintService(
        ApplicationDbContext context,
        IHttpContextAccessor httpContextAccessor,
        ILogger<PrintService> logger,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _configuration = configuration;
        _environment = environment;
    }

    public async Task<UploadResult> UploadDocumentAsync(IFormFile file)
    {
        try
        {

            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File không hợp lệ");
            }

            var allowedTypes = await GetAllowedFileTypesAsync();
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            
            if (!allowedTypes.Contains(fileExtension))
            {
                throw new ArgumentException($"File type {fileExtension} không được phép. Chỉ chấp nhận: {string.Join(", ", allowedTypes)}");
            }

            var maxFileSize = _configuration.GetValue<long>("FileUpload:MaxFileSizeBytes", 52428800); // 50MB default
            if (file.Length > maxFileSize)
            {
                throw new ArgumentException($"File quá lớn. Kích thước tối đa: {maxFileSize / 1024 / 1024}MB");
            }

            var webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadPath = Path.Combine(webRootPath, "uploads");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var pageCount = await EstimatePageCountAsync(filePath, fileExtension);

            return new UploadResult
            {
                FileName = file.FileName,
                FilePath = $"/uploads/{fileName}",
                FileSize = file.Length,
                PageCount = pageCount,
                UploadedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file");
            throw;
        }
    }

    public async Task<List<PrinterDto>> GetAvailablePrintersAsync()
    {
        var printers = await _context.Printers
            .Where(p => p.Status == PrinterStatus.Enabled)
            .Select(p => new PrinterDto
            {
                Id = p.Id,
                PrinterCode = p.PrinterCode,
                Brand = p.Brand,
                Model = p.Model,
                Description = p.Description,
                Location = p.Building + " - " + p.Room,
                Status = p.Status.ToString(),
                QueueCount = p.QueueCount,
                SupportsA3 = p.SupportsA3,
                SupportsColor = p.SupportsColor
            })
            .ToListAsync();

        return printers;
    }

    public async Task<PrintJobDto> SubmitPrintJobAsync(PrintJobRequest request)
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {

                var userId = GetCurrentUserId();
                

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    throw new UnauthorizedAccessException("User không tồn tại");
                }

                var printer = await _context.Printers.FindAsync(request.PrinterId);
                if (printer == null || printer.Status != PrinterStatus.Enabled)
                {
                    throw new ArgumentException("Máy in không khả dụng");
                }

                var pagesConsumed = await CalculatePagesConsumedAsync(
                    request.PaperSize, 
                    request.PageCount, 
                    request.Copies
                );

                if (user.PageBalance < pagesConsumed)
                {
                    throw new InvalidOperationException($"Số dư không đủ. Cần {pagesConsumed} trang, còn {user.PageBalance} trang");
                }

                user.PageBalance -= pagesConsumed;

                var printJob = new PrintJob
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    PrinterId = request.PrinterId,
                    FileName = request.FileName,
                    FilePath = request.FilePath,
                    PaperSize = Enum.Parse<PaperSize>(request.PaperSize),
                    PagesToPrint = request.PagesToPrint,
                    Copies = request.Copies,
                    Sides = request.Duplex ? PrintSides.Two : PrintSides.One,
                    PagesConsumed = pagesConsumed,
                    Status = PrintJobStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                _context.PrintJobs.Add(printJob);
                

                printer.QueueCount++;

                await _context.SaveChangesAsync();

                await LogActivityAsync(userId, "PRINT_JOB_SUBMITTED", "PrintJob", printJob.Id, new
                {
                    FileName = request.FileName,
                    Printer = printer.Model,
                    PagesConsumed = pagesConsumed
                });

                await transaction.CommitAsync();

                BackgroundJob.Enqueue<IPrintService>(x => x.ProcessPrintJobAsync(printJob.Id));

                return new PrintJobDto
                {
                    Id = printJob.Id,
                    FileName = printJob.FileName,
                    PrinterName = $"{printer.Brand} {printer.Model}",
                    PaperSize = printJob.PaperSize.ToString(),
                    PagesConsumed = printJob.PagesConsumed,
                    Status = printJob.Status.ToString(),
                    CreatedAt = printJob.CreatedAt
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error submitting print job");
                throw;
            }
        });
    }

    public async Task ProcessPrintJobAsync(Guid jobId)
    {
        var job = await _context.PrintJobs.FindAsync(jobId);
        if (job == null) return;

        try
        {

            job.Status = PrintJobStatus.Printing;
            job.StartedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Print job {jobId} is Printing...");

            double delaySeconds = Math.Max(job.PagesConsumed * 0.5, 2.0); // Tối thiểu 2 giây
            await Task.Delay(TimeSpan.FromSeconds(delaySeconds));

            job.Status = PrintJobStatus.Completed;
            job.CompletedAt = DateTime.UtcNow;
            

            var printer = await _context.Printers.FindAsync(job.PrinterId);
            if (printer != null && printer.QueueCount > 0)
            {
                printer.QueueCount--;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation($"Print job {jobId} completed after {delaySeconds}s");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error processing print job {jobId}");
            

            try 
            {
                var printer = await _context.Printers.FindAsync(job.PrinterId);
                if (printer != null && printer.QueueCount > 0)
                {
                    printer.QueueCount--;
                    job.Status = PrintJobStatus.Failed;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception innerEx)
            {
                _logger.LogError(innerEx, "Error updating printer queue count during failure cleanup");
            }

        }
    }

    public async Task<PagedResult<PrintJobDto>> GetPrintHistoryAsync(
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize)
    {
        var userId = GetCurrentUserId();

        var query = _context.PrintJobs
            .Where(j => j.UserId == userId)
            .Include(j => j.Printer)
            .AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(j => j.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(j => j.CreatedAt <= endDate.Value);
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

    public async Task<PrintJobDto> GetPrintJobDetailAsync(Guid id)
    {
        var userId = GetCurrentUserId();

        var job = await _context.PrintJobs
            .Include(j => j.Printer)
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);

        if (job == null)
        {
            throw new KeyNotFoundException("Không tìm thấy print job");
        }

        return new PrintJobDto
        {
            Id = job.Id,
            FileName = job.FileName,
            FilePath = job.FilePath,
            PrinterName = $"{job.Printer.Brand} {job.Printer.Model}",
            PaperSize = job.PaperSize.ToString(),
            PagesToPrint = job.PagesToPrint,
            Copies = job.Copies,
            Duplex = job.Sides == PrintSides.Two,
            PagesConsumed = job.PagesConsumed,
            Status = job.Status.ToString(),
            CreatedAt = job.CreatedAt,
            CompletedAt = job.CompletedAt
        };
    }

    public async Task<int> CalculatePagesConsumedAsync(string paperSize, int pages, int copies)
    {
        await Task.CompletedTask; // Async for consistency
        
        int multiplier = paperSize.ToUpper() == "A3" ? 2 : 1;
        return pages * copies * multiplier;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("User chưa đăng nhập");
        }

        return userId;
    }

    private async Task<List<string>> GetAllowedFileTypesAsync()
    {
        var config = await _context.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == "allowed_file_types");

        List<string> types;
        if (config != null && !string.IsNullOrEmpty(config.ConfigValue))
        {
            types = config.ConfigValue.Split(',').Select(t => t.Trim().ToLower()).ToList();
        }
        else
        {

            types = new List<string> { "pdf", "doc", "docx", "ppt", "pptx" };
        }

        return types.Select(t => t.StartsWith(".") ? t : "." + t).ToList();
    }

    private async Task<int> EstimatePageCountAsync(string filePath, string extension)
    {

        await Task.CompletedTask;
        
        return new Random().Next(1, 50); // Placeholder
    }

    private async Task LogActivityAsync(Guid userId, string action, string? entityType, Guid? entityId, object? details)
    {
        var log = new ActivityLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = System.Text.Json.JsonSerializer.Serialize(details),
            IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
            CreatedAt = DateTime.UtcNow
        };

        _context.ActivityLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}

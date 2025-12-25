using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class PrinterManagementService : IPrinterManagementService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PrinterManagementService> _logger;

    public PrinterManagementService(
        ApplicationDbContext context,
        ILogger<PrinterManagementService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<PrinterDto>> GetAllPrintersAsync()
    {
        var printers = await _context.Printers
            .OrderBy(p => p.Building)
            .ThenBy(p => p.Room)
            .ThenBy(p => p.Model)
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

    public async Task<PrinterDto> AddPrinterAsync(PrinterDto printerDto)
    {
        try
        {
            var printer = new Printer
            {
                Id = Guid.NewGuid(),
                PrinterCode = string.IsNullOrWhiteSpace(printerDto.PrinterCode) 
                    ? $"P-{Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper()}" 
                    : printerDto.PrinterCode,
                Brand = printerDto.Brand,
                Model = printerDto.Model,
                Description = printerDto.Description ?? string.Empty,
                Status = Enum.Parse<PrinterStatus>(printerDto.Status ?? "Enabled"),
                SupportsA3 = printerDto.SupportsA3,
                SupportsColor = printerDto.SupportsColor
            };

            if (!string.IsNullOrEmpty(printerDto.Location))
            {
                var parts = printerDto.Location.Split('-');
                printer.Building = parts[0].Trim();
                printer.Room = parts.Length > 1 ? parts[1].Trim() : "";
            }
            else
            {
                printer.Building = "Unknown";
                printer.Room = "Unknown";
            }

            _context.Printers.Add(printer);
            await _context.SaveChangesAsync();

            printerDto.Id = printer.Id;
            printerDto.PrinterCode = printer.PrinterCode;
            return printerDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding printer");
            throw;
        }
    }

    public async Task<PrinterDto> UpdatePrinterAsync(Guid id, PrinterDto printerDto)
    {
        var printer = await _context.Printers.FindAsync(id);
        
        if (printer == null)
        {
            throw new KeyNotFoundException("Không tìm thấy máy in");
        }

        printer.Brand = printerDto.Brand;
        printer.Model = printerDto.Model;
        printer.Description = printerDto.Description ?? string.Empty;
        printer.PrinterCode = string.IsNullOrWhiteSpace(printerDto.PrinterCode) ? printer.PrinterCode : printerDto.PrinterCode;

        if (!string.IsNullOrEmpty(printerDto.Location))
        {
            var parts = printerDto.Location.Split('-');
            printer.Building = parts[0].Trim();
            printer.Room = parts.Length > 1 ? parts[1].Trim() : "";
        }
        
        if (!string.IsNullOrEmpty(printerDto.Status))
        {
            printer.Status = Enum.Parse<PrinterStatus>(printerDto.Status);
        }

        printer.SupportsA3 = printerDto.SupportsA3;
        printer.SupportsColor = printerDto.SupportsColor;

        await _context.SaveChangesAsync();

        return new PrinterDto
        {
            Id = printer.Id,
            PrinterCode = printer.PrinterCode,
            Brand = printer.Brand,
            Model = printer.Model,
            Description = printer.Description,
            Location = printer.Location,
            Status = printer.Status.ToString(),
            QueueCount = printer.QueueCount,
            SupportsA3 = printer.SupportsA3,
            SupportsColor = printer.SupportsColor
        };
    }

    public async Task<PrinterDto> UpdatePrinterStatusAsync(Guid id, string status)
    {
        var printer = await _context.Printers.FindAsync(id);
        
        if (printer == null)
        {
            throw new KeyNotFoundException("Không tìm thấy máy in");
        }

        printer.Status = Enum.Parse<PrinterStatus>(status);
        await _context.SaveChangesAsync();

        return new PrinterDto
        {
            Id = printer.Id,
            Brand = printer.Brand,
            Model = printer.Model,
            Description = printer.Description,
            Location = printer.Location,
            Status = printer.Status.ToString(),
            SupportsA3 = printer.SupportsA3,
            SupportsColor = printer.SupportsColor
        };
    }

    public async Task DeletePrinterAsync(Guid id)
    {
        var printer = await _context.Printers.FindAsync(id);
        
        if (printer == null)
        {
            throw new KeyNotFoundException("Không tìm thấy máy in");
        }

        var hasPendingJobs = await _context.PrintJobs
            .AnyAsync(j => j.PrinterId == id && j.Status == PrintJobStatus.Pending);

        if (hasPendingJobs)
        {
            throw new InvalidOperationException("Không thể xóa máy in đang có công việc chờ xử lý");
        }

        _context.Printers.Remove(printer);
        await _context.SaveChangesAsync();
    }
}

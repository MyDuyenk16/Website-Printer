using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class LogService : ILogService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LogService> _logger;

    public LogService(
        ApplicationDbContext context,
        ILogger<LogService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<ActivityLogDto>> GetActivityLogsAsync(
        Guid? userId,
        Guid? printerId,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize)
    {
        var query = _context.ActivityLogs
            .Include(l => l.User)
            .AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(l => l.UserId == userId.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(l => l.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(l => l.CreatedAt <= endDate.Value);
        }

        if (printerId.HasValue)
        {
            query = query.Where(l => l.EntityType == "PrintJob" && 
                                    l.Details != null && 
                                    l.Details.Contains(printerId.Value.ToString()));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new ActivityLogDto
            {
                Id = l.Id,
                UserId = l.UserId,
                UserName = l.User != null ? l.User.FullName : null,
                Action = l.Action,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                Details = l.Details,
                IpAddress = l.IpAddress,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<ActivityLogDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task LogActivityAsync(
        Guid? userId,
        string action,
        string? entityType = null,
        Guid? entityId = null,
        object? details = null,
        string? ipAddress = null)
    {
        var log = new ActivityLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details is string s ? s : System.Text.Json.JsonSerializer.Serialize(details),
            IpAddress = ipAddress,
            CreatedAt = DateTime.UtcNow
        };

        _context.ActivityLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}

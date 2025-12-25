using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class PageAllocationService : IPageAllocationService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfigService _configService;
    private readonly ILogger<PageAllocationService> _logger;

    public PageAllocationService(
        ApplicationDbContext context,
        IConfigService configService,
        ILogger<PageAllocationService> logger)
    {
        _context = context;
        _configService = configService;
        _logger = logger;
    }

    public async Task AllocatePagesAsync()
    {
        await AllocatePagesToAllStudentsAsync();
    }

    public async Task<int> AllocatePagesToAllStudentsAsync()
    {
        var defaultPages = await _configService.GetDefaultPagesPerSemesterAsync();
        var students = await _context.Users
            .Where(u => u.Role == UserRole.Student)
            .ToListAsync();

        int count = 0;
        foreach (var student in students)
        {
            await AllocatePagesToStudentAsync(student.Id, defaultPages);
            count++;
        }

        _logger.LogInformation($"Allocated {defaultPages} pages to {count} students");
        return count;
    }

    public async Task AllocatePagesToStudentAsync(Guid userId, int pages)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException("User không tồn tại");
        }

        var allocation = new PageAllocation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PagesAllocated = pages,
            Semester = GetCurrentSemester(),
            AllocationDate = DateTime.UtcNow
        };

        _context.PageAllocations.Add(allocation);

        user.PageBalance += pages;

        await _context.SaveChangesAsync();

        _logger.LogInformation($"Allocated {pages} pages to user {userId}");
    }

    public async Task<List<PageAllocation>> GetAllocationHistoryAsync(Guid userId)
    {
        var allocations = await _context.PageAllocations
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.AllocationDate)
            .ToListAsync();

        return allocations;
    }

    public async Task<bool> HasAllocatedForCurrentSemesterAsync(Guid userId)
    {
        var currentSemester = GetCurrentSemester();
        var exists = await _context.PageAllocations
            .AnyAsync(a => a.UserId == userId && a.Semester == currentSemester);

        return exists;
    }

    private string GetCurrentSemester()
    {
        var now = DateTime.Now;
        var year = now.Year;
        

        int semester;
        if (now.Month >= 1 && now.Month <= 5)
            semester = 1;
        else if (now.Month >= 6 && now.Month <= 8)
            semester = 2;
        else
            semester = 3;

        return $"{year}-S{semester}";
    }
}

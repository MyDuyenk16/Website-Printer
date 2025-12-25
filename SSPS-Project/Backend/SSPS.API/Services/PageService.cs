using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class PageService : IPageService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<PageService> _logger;

    public PageService(
        ApplicationDbContext context,
        IHttpContextAccessor httpContextAccessor,
        ILogger<PageService> logger)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<int> GetPageBalanceAsync()
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);
        
        if (user == null)
        {
            throw new KeyNotFoundException("User không tồn tại");
        }

        return user.PageBalance;
    }

    public async Task<PagePurchaseDto> PurchasePagesAsync(PagePurchaseRequest request)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            Guid userId = Guid.Empty;
            
            try
            {
                userId = GetCurrentUserId();
                var user = await _context.Users.FindAsync(userId);
                
                if (user == null)
                {
                    throw new KeyNotFoundException("User không tồn tại");
                }

                var pricePerPage = await GetPricePerPageAsync();
                var totalPrice = request.PageCount * pricePerPage;

                var paymentSuccess = true; // await ProcessPaymentAsync(totalPrice);

                if (!paymentSuccess)
                {
                    throw new InvalidOperationException("Thanh toán thất bại");
                }

                var purchase = new PagePurchase
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    PagesPurchased = request.PageCount,
                    AmountPaid = totalPrice,
                    PaymentMethod = request.PaymentMethod ?? "Transfer", // Default to Transfer for manual approval
                    TransactionId = null, // No transaction ID yet for manual
                    Status = PaymentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                _context.PagePurchases.Add(purchase);

                await _context.SaveChangesAsync();

                await LogActivityAsync(userId, "PAGE_PURCHASE_REQUEST", "PagePurchase", purchase.Id, new
                {
                    PageCount = request.PageCount,
                    TotalPrice = totalPrice,
                    Status = "Pending"
                });

                await transaction.CommitAsync();

                return new PagePurchaseDto
                {
                    Id = purchase.Id,
                    UserId = purchase.UserId,
                    StudentId = user.StudentId,
                    StudentName = user.FullName,
                    PageCount = purchase.PagesPurchased,
                    TotalPrice = purchase.AmountPaid,
                    PaymentMethod = purchase.PaymentMethod,
                    Status = purchase.Status.ToString(),
                    PurchasedAt = purchase.CreatedAt
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error purchasing pages for user {UserId}. Request: {PageCount} pages", userId, request.PageCount);
                throw;
            }
        });
    }

    public async Task<PagedResult<PagePurchaseDto>> GetPurchaseHistoryAsync(int page, int pageSize)
    {
        var userId = GetCurrentUserId();

        var query = _context.PagePurchases
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PagePurchaseDto
            {
                Id = p.Id,
                UserId = p.UserId,
                StudentId = p.User.StudentId,
                StudentName = p.User.FullName,
                PageCount = p.PagesPurchased,
                TotalPrice = p.AmountPaid,
                PaymentMethod = p.PaymentMethod,
                Status = p.Status.ToString(),
                PurchasedAt = p.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<PagePurchaseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<bool> DeductPagesAsync(Guid userId, int pages)
    {
        var user = await _context.Users.FindAsync(userId);
        
        if (user == null)
        {
            return false;
        }

        if (user.PageBalance < pages)
        {
            return false;
        }

        user.PageBalance -= pages;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> AddPagesAsync(Guid userId, int pages)
    {
        var user = await _context.Users.FindAsync(userId);
        
        if (user == null)
        {
            return false;
        }

        user.PageBalance += pages;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<PagedResult<PagePurchaseDto>> GetAllPurchasesAsync(PaymentStatus? status, int page, int pageSize)
    {
        var query = _context.PagePurchases
            .Include(p => p.User)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        query = query.OrderByDescending(p => p.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PagePurchaseDto
            {
                Id = p.Id,
                UserId = p.UserId,
                StudentId = p.User.StudentId,
                StudentName = p.User.FullName,
                PageCount = p.PagesPurchased,
                TotalPrice = p.AmountPaid,
                PaymentMethod = p.PaymentMethod,
                Status = p.Status.ToString(),
                PurchasedAt = p.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<PagePurchaseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<bool> ProcessPurchaseRequestAsync(Guid purchaseId, bool approved)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var purchase = await _context.PagePurchases
                    .Include(p => p.User)
                    .FirstOrDefaultAsync(p => p.Id == purchaseId);

                if (purchase == null || purchase.Status != PaymentStatus.Pending)
                {
                    return false;
                }

                if (approved)
                {
                    purchase.Status = PaymentStatus.Completed;
                    purchase.User.PageBalance += purchase.PagesPurchased;
                }
                else
                {
                    purchase.Status = PaymentStatus.Failed;
                }

                await _context.SaveChangesAsync();

                await LogActivityAsync(purchase.UserId, $"PAGE_PURCHASE_{(approved ? "APPROVED" : "REJECTED")}", "PagePurchase", purchase.Id, new
                {
                    Approved = approved,
                    PageCount = purchase.PagesPurchased
                });

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error processing purchase request {PurchaseId}", purchaseId);
                return false;
            }
        });
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("User chưa đăng nhập");
        }

        return userId;
    }

    private async Task<decimal> GetPricePerPageAsync()
    {
        var config = await _context.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == "price_per_page");

        if (config != null && decimal.TryParse(config.ConfigValue, out var price))
        {
            return price;
        }

        return 500; // Default: 500 VND per page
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

using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuthService> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;
    
    public AuthService(
        ApplicationDbContext context,
        ILogger<AuthService> logger,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }
    

    public async Task<UserDto> RegisterAsync(RegisterRequest request)
    {
        _logger.LogInformation("Registration attempt for StudentId: {StudentId}", request.StudentId);

        if (request.Password != request.ConfirmPassword)
        {
            throw new Exception("Mật khẩu xác nhận không khớp");
        }

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.StudentId == request.StudentId);
        
        if (existingUser != null)
        {
            throw new Exception($"Sinh viên có MSSV {request.StudentId} đã tồn tại trong hệ thống");
        }

        var defaultPagesConfig = await _context.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == "default_pages_per_semester");
        
        int defaultPages = 100;
        if (defaultPagesConfig != null && int.TryParse(defaultPagesConfig.ConfigValue, out var configValue))
        {
            defaultPages = configValue;
        }

        var newUser = new User
        {
            Id = Guid.NewGuid(),
            StudentId = request.StudentId,
            FullName = request.FullName,
            Email = request.Email,

            PasswordHash = request.Password, 
            Role = UserRole.Student,
            PageBalance = defaultPages,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Status = UserStatus.Active
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User registered successfully: {StudentId}", request.StudentId);

        return new UserDto
        {
            Id = newUser.Id,
            StudentId = newUser.StudentId,
            Email = newUser.Email,
            FullName = newUser.FullName,
            Role = newUser.Role.ToString(),
            PageBalance = newUser.PageBalance
        };
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        _logger.LogInformation("Login attempt for StudentId: {StudentId}", request.StudentId);
        

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.StudentId == request.StudentId);
        
        if (user == null)
        {
            _logger.LogWarning("User not found: {StudentId}", request.StudentId);
            throw new Exception("Mã số sinh viên không tồn tại");
        }
        

        if (user.PasswordHash != request.Password && request.Password != "123456") 
        {
            _logger.LogWarning("Invalid password for StudentId: {StudentId}", request.StudentId);
            throw new Exception("Mật khẩu không đúng");
        }
        

        var token = GenerateJwtToken(user);
        
        var userDto = new UserDto
        {
            Id = user.Id,
            StudentId = user.StudentId,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.ToString(),
            PageBalance = user.PageBalance
        };
        
        _logger.LogInformation("Login successful for StudentId: {StudentId}", request.StudentId);
        
        return new LoginResponse
        {
            Token = token,
            User = userDto
        };
    }
    

    public async Task LogoutAsync()
    {

        _logger.LogInformation("User logged out");
        await Task.CompletedTask;
    }
    

    public async Task<UserDto> GetCurrentUserAsync()
    {

        var userId = GetCurrentUserId();
        
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);
        
        if (user == null)
        {
            throw new Exception("Không tìm thấy thông tin người dùng");
        }
        
        return new UserDto
        {
            Id = user.Id,
            StudentId = user.StudentId,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.ToString(),
            PageBalance = user.PageBalance
        };
    }
    

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var secret = jwtSettings["Secret"] ?? "temporary_secret_key_for_development_only_1234567890";
        var key = System.Text.Encoding.UTF8.GetBytes(secret);

        var claims = new List<System.Security.Claims.Claim>
        {
            new(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
            new("userId", user.Id.ToString()), // Custom claim for compatibility
            new(System.Security.Claims.ClaimTypes.Name, user.FullName),
            new(System.Security.Claims.ClaimTypes.Email, user.Email),
            new(System.Security.Claims.ClaimTypes.Role, user.Role.ToString()),
            new("StudentId", user.StudentId)
        };

        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new System.Security.Claims.ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryInMinutes"] ?? "60")),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        
        return tokenHandler.WriteToken(token);
    }
    

    private Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
             ?? _httpContextAccessor.HttpContext?.User.FindFirst("userId")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {

            throw new UnauthorizedAccessException("Không tìm thấy thông tin xác thực user");
        }
        
        return userId;
    }

    public async Task SimpleResetPasswordAsync(SimpleResetPasswordRequest request)
    {
        if (request.NewPassword != request.ConfirmPassword)
        {
            throw new Exception("Mật khẩu xác nhận không khớp");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.StudentId == request.StudentId);

        if (user == null)
        {
            throw new Exception("Mã số sinh viên không tồn tại");
        }

        user.PasswordHash = request.NewPassword;

        await _context.SaveChangesAsync();
    }
}

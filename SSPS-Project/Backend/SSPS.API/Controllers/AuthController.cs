using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSPS.API.Services;

namespace SSPS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;
    
    public AuthController(
        IAuthService authService,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }
    

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            _logger.LogInformation("Login attempt for StudentId: {StudentId}", request.StudentId);
            
            var result = await _authService.LoginAsync(request);
            
            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Data = result,
                Message = "Đăng nhập thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed for StudentId: {StudentId}", request.StudentId);
            
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Đăng nhập thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var result = await _authService.RegisterAsync(request);

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Data = result,
                Message = "Đăng ký thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Registration failed for StudentId: {StudentId}", request.StudentId);

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Đăng ký thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> Logout()
    {
        try
        {
            await _authService.LogoutAsync();
            
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đăng xuất thành công"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Logout failed");
            
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Đăng xuất thất bại",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
        {
            var user = await _authService.GetCurrentUserAsync();
            
            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Data = user
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get current user");
            
            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Không thể lấy thông tin người dùng",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("simple-reset")]
    [AllowAnonymous]
    public async Task<IActionResult> SimpleReset([FromBody] SimpleResetPasswordRequest request)
    {
        try
        {
            await _authService.SimpleResetPasswordAsync(request);
            return Ok(new ApiResponse<object>(true, "Cập nhật mật khẩu thành công", null));
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<object>(false, ex.Message, null));
        }
    }
}

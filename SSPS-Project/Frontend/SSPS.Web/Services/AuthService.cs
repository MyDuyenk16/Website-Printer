using System.Net.Http.Json;
using System.Text.Json;
using Blazored.LocalStorage;
using SSPS.Web.Models;

namespace SSPS.Web.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    private readonly Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider _authStateProvider;
    private const string TOKEN_KEY = "authToken";
    private const string USER_KEY = "currentUser";

    public event Action? OnUserChanged;

    public AuthService(
        HttpClient httpClient, 
        ILocalStorageService localStorage,
        Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<ApiResponse<UserDto>> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/auth/register", request);
            return await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>()
                   ?? new ApiResponse<UserDto> 
                   { 
                       Success = false, 
                       Message = "Đăng ký thất bại" 
                   };
        }
        catch (Exception ex)
        {
            return new ApiResponse<UserDto>
            {
                Success = false,
                Message = "Lỗi kết nối đến server",
                Errors = new List<string> { ex.Message }
            };
        }
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", request);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponse>>();
                
                if (result?.Success == true && result.Data != null)
                {

                    await _localStorage.SetItemAsync(TOKEN_KEY, result.Data.Token);
                    await _localStorage.SetItemAsync(USER_KEY, result.Data.User);
                    

                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Data.Token);

                    if (_authStateProvider is CustomAuthStateProvider customProvider)
                    {
                        customProvider.MarkUserAsAuthenticated(result.Data.Token);
                    }
                }
                
                return result ?? new ApiResponse<LoginResponse> 
                { 
                    Success = false, 
                    Message = "Lỗi không xác định" 
                };
            }
            else
            {
                var error = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponse>>();
                return error ?? new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Đăng nhập thất bại"
                };
            }
        }
        catch (Exception ex)
        {
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "Lỗi kết nối đến server",
                Errors = new List<string> { ex.Message }
            };
        }
    }

    public async Task LogoutAsync()
    {

        await _localStorage.RemoveItemAsync(TOKEN_KEY);
        await _localStorage.RemoveItemAsync(USER_KEY);
        

        _httpClient.DefaultRequestHeaders.Authorization = null;

        if (_authStateProvider is CustomAuthStateProvider customProvider)
        {
            customProvider.MarkUserAsLoggedOut();
        }
    }

    public async Task<ApiResponse<UserDto>> GetCurrentUserAsync(bool forceRefresh = false)
    {
        try
        {
            if (!forceRefresh)
            {

                var user = await _localStorage.GetItemAsync<UserDto>(USER_KEY);
                
                if (user != null)
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = true,
                        Data = user
                    };
                }
            }
            

            var response = await _httpClient.GetFromJsonAsync<ApiResponse<UserDto>>("/api/auth/me");
            
            if (response?.Success == true && response.Data != null)
            {

                await _localStorage.SetItemAsync(USER_KEY, response.Data);
                

                OnUserChanged?.Invoke();
            }
            
            return response ?? new ApiResponse<UserDto>
            {
                Success = false,
                Message = "Không thể lấy thông tin người dùng"
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<UserDto>
            {
                Success = false,
                Message = "Lỗi khi lấy thông tin người dùng",
                Errors = new List<string> { ex.Message }
            };
        }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await _localStorage.GetItemAsync<string>(TOKEN_KEY);
        return !string.IsNullOrEmpty(token);
    }

    public async Task InitializeAsync()
    {
        var token = await _localStorage.GetItemAsync<string>(TOKEN_KEY);
        
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<ApiResponse<object>> SimpleResetPasswordAsync(SimpleResetPasswordRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/simple-reset", request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<object>>() ?? new ApiResponse<object>(false, "Lỗi kết nối server", null);
    }
}

using Microsoft.EntityFrameworkCore;
using SSPS.API.Data;
using SSPS.API.Models.Entities;

namespace SSPS.API.Services;

public class ConfigService : IConfigService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ConfigService> _logger;

    public ConfigService(
        ApplicationDbContext context,
        ILogger<ConfigService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<SystemConfigDto>> GetAllConfigsAsync()
    {
        var configs = await _context.SystemConfigs
            .OrderBy(c => c.ConfigKey)
            .Select(c => new SystemConfigDto
            {
                Id = c.Id,
                ConfigKey = c.ConfigKey,
                ConfigValue = c.ConfigValue,
                Description = c.Description
            })
            .ToListAsync();

        return configs;
    }

    public async Task<SystemConfigDto?> GetConfigByKeyAsync(string key)
    {
        var config = await _context.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == key);

        if (config == null) return null;

        return new SystemConfigDto
        {
            Id = config.Id,
            ConfigKey = config.ConfigKey,
            ConfigValue = config.ConfigValue,
            Description = config.Description
        };
    }

    public async Task<string?> GetConfigValueAsync(string key)
    {
        var config = await _context.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == key);

        return config?.ConfigValue;
    }

    public async Task<SystemConfigDto> UpdateConfigAsync(string key, string value)
    {
        var config = await _context.SystemConfigs
            .FirstOrDefaultAsync(c => c.ConfigKey == key);

        if (config == null)
        {

            config = new SystemConfig
            {
                Id = Guid.NewGuid(),
                ConfigKey = key,
                ConfigValue = value,
                UpdatedAt = DateTime.UtcNow
            };
            _context.SystemConfigs.Add(config);
        }
        else
        {
            config.ConfigValue = value;
            config.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return new SystemConfigDto
        {
            Id = config.Id,
            ConfigKey = config.ConfigKey,
            ConfigValue = config.ConfigValue,
            Description = config.Description
        };
    }

    public async Task<int> GetDefaultPagesPerSemesterAsync()
    {
        var value = await GetConfigValueAsync("default_pages_per_semester");
        return int.TryParse(value, out var pages) ? pages : 100; // Default 100 pages
    }

    public async Task<List<string>> GetAllowedFileTypesAsync()
    {
        var value = await GetConfigValueAsync("allowed_file_types");
        if (string.IsNullOrEmpty(value))
        {
            return new List<string> { ".pdf", ".doc", ".docx", ".ppt", ".pptx" };
        }

        return value.Split(',').Select(t => t.Trim().ToLower()).ToList();
    }

    public async Task<decimal> GetPricePerPageAsync()
    {
        var value = await GetConfigValueAsync("price_per_page");
        return decimal.TryParse(value, out var price) ? price : 500; // Default 500 VND
    }
}

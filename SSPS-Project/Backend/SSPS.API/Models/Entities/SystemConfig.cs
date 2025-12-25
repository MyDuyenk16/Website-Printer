using System.ComponentModel.DataAnnotations;

namespace SSPS.API.Models.Entities;

public class SystemConfig
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    [Required]
    [MaxLength(100)]
    public string ConfigKey { get; set; } = string.Empty;
    

    [Required]
    public string ConfigValue { get; set; } = string.Empty;
    

    public string? Description { get; set; }
    

    public Guid? UpdatedBy { get; set; }
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

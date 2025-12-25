using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSPS.API.Models.Entities;

public class ActivityLog
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    public Guid? UserId { get; set; }
    

    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty;
    

    [MaxLength(50)]
    public string? EntityType { get; set; }
    

    public Guid? EntityId { get; set; }
    

    public string? Details { get; set; }
    

    [MaxLength(45)]
    public string? IpAddress { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    

    [ForeignKey("UserId")]
    public virtual User? User { get; set; }
}

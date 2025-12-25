using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSPS.API.Models.Entities;

public class PageAllocation
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    [Required]
    public Guid UserId { get; set; }
    

    [Required]
    public int PagesAllocated { get; set; }
    

    [Required]
    [MaxLength(20)]
    public string Semester { get; set; } = string.Empty;
    

    [Required]
    public DateTime AllocationDate { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;
}

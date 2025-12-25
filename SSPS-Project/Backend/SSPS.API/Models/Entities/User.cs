using System.ComponentModel.DataAnnotations;

namespace SSPS.API.Models.Entities;

public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    [Required]
    [MaxLength(20)]
    public string StudentId { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string FullName { get; set; } = string.Empty;
    

    [Required]
    public UserRole Role { get; set; } = UserRole.Student;
    

    public int PageBalance { get; set; } = 0;

    [MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    public UserStatus Status { get; set; } = UserStatus.Active;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    

    public virtual ICollection<PrintJob> PrintJobs { get; set; } = new List<PrintJob>();
    public virtual ICollection<PagePurchase> PagePurchases { get; set; } = new List<PagePurchase>();
    public virtual ICollection<PageAllocation> PageAllocations { get; set; } = new List<PageAllocation>();
    public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
}

public enum UserRole
{
    Student,  // Sinh viên
    SPSO      // Student Printing Service Officer
}

public enum UserStatus
{
    Active,
    Inactive,
    Blocked
}

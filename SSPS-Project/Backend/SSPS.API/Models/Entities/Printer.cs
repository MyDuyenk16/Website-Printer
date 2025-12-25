using System.ComponentModel.DataAnnotations;

namespace SSPS.API.Models.Entities;

public class Printer
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    [Required]
    [MaxLength(50)]
    public string PrinterCode { get; set; } = string.Empty;
    

    [Required]
    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;
    

    [Required]
    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;
    

    public string? Description { get; set; }
    

    [Required]
    [MaxLength(100)]
    public string Building { get; set; } = string.Empty;
    

    [Required]
    [MaxLength(50)]
    public string Room { get; set; } = string.Empty;
    

    public int QueueCount { get; set; } = 0;
    
    public bool SupportsA3 { get; set; } = true;
    public bool SupportsColor { get; set; } = false;

    public PrinterStatus Status { get; set; } = PrinterStatus.Enabled;
    

    public string Location => $"{Building} - {Room}";
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    

    public virtual ICollection<PrintJob> PrintJobs { get; set; } = new List<PrintJob>();
}

public enum PrinterStatus
{
    Enabled,   // Đang hoạt động
    Disabled   // Đã tắt
}

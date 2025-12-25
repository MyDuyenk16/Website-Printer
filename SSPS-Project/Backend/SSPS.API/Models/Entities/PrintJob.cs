using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSPS.API.Models.Entities;

public class PrintJob
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    [Required]
    public Guid UserId { get; set; }
    

    [Required]
    public Guid PrinterId { get; set; }
    

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;
    

    [Required]
    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;
    

    [Required]
    [MaxLength(50)]
    public string FileType { get; set; } = string.Empty;
    

    [Required]
    public PaperSize PaperSize { get; set; }
    

    public string? PagesToPrint { get; set; }
    

    [Required]
    public int TotalPages { get; set; }
    

    [Required]
    public PrintSides Sides { get; set; } = PrintSides.One;
    

    [Required]
    public int Copies { get; set; } = 1;
    

    [Required]
    public int PagesConsumed { get; set; }
    

    public PrintJobStatus Status { get; set; } = PrintJobStatus.Pending;
    

    public DateTime? StartedAt { get; set; }
    

    public DateTime? CompletedAt { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;
    
    [ForeignKey("PrinterId")]
    public virtual Printer Printer { get; set; } = null!;
}

public enum PaperSize
{
    A3,
    A4
}

public enum PrintSides
{
    One,
    Two
}

public enum PrintJobStatus
{
    Pending,
    Printing,
    Completed,
    Failed,
    Cancelled
}

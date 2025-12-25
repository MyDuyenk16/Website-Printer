using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSPS.API.Models.Entities;

public class SystemReport
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    [Required]
    public ReportType ReportType { get; set; }
    

    [Required]
    [MaxLength(20)]
    public string Period { get; set; } = string.Empty;
    

    public int? TotalPrintJobs { get; set; }
    

    public int? TotalPagesPrinted { get; set; }
    

    [Column(TypeName = "decimal(12,2)")]
    public decimal? TotalRevenue { get; set; }
    

    public string? ReportData { get; set; }
    

    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public enum ReportType
{
    Monthly,  // Báo cáo tháng
    Yearly    // Báo cáo năm
}

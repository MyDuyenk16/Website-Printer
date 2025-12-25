using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSPS.API.Models.Entities;

public class PagePurchase
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    

    [Required]
    public Guid UserId { get; set; }
    

    [Required]
    public int PagesPurchased { get; set; }
    

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal AmountPaid { get; set; }
    

    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "SIUPay";
    

    [MaxLength(255)]
    public string? TransactionId { get; set; }
    

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;
}

public enum PaymentStatus
{
    Pending,    // Đang chờ
    Completed,  // Thành công
    Failed      // Thất bại
}

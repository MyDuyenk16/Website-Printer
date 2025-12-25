using Microsoft.EntityFrameworkCore;
using SSPS.API.Models.Entities;

namespace SSPS.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    

    public DbSet<User> Users { get; set; }
    public DbSet<Printer> Printers { get; set; }
    public DbSet<PrintJob> PrintJobs { get; set; }
    public DbSet<PagePurchase> PagePurchases { get; set; }
    public DbSet<SystemConfig> SystemConfigs { get; set; }
    public DbSet<PageAllocation> PageAllocations { get; set; }
    public DbSet<SystemReport> SystemReports { get; set; }
    public DbSet<ActivityLog> ActivityLogs { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        

        

        modelBuilder.Entity<User>()
            .HasIndex(u => u.StudentId)
            .IsUnique();
        
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        

        modelBuilder.Entity<Printer>()
            .HasIndex(p => p.PrinterCode)
            .IsUnique();
        

        modelBuilder.Entity<PagePurchase>()
            .HasIndex(pp => pp.TransactionId)
            .IsUnique();
        

        modelBuilder.Entity<SystemConfig>()
            .HasIndex(sc => sc.ConfigKey)
            .IsUnique();
        

        

        modelBuilder.Entity<SystemConfig>().HasData(
            new SystemConfig
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                ConfigKey = "default_pages_per_semester",
                ConfigValue = "100",
                Description = "Số trang mặc định cấp cho sinh viên mỗi học kỳ"
            },
            new SystemConfig
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                ConfigKey = "allocation_date",
                ConfigValue = "2025-01-15",
                Description = "Ngày cấp phát trang in mặc định"
            },
            new SystemConfig
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                ConfigKey = "allowed_file_types",
                ConfigValue = "pdf,doc,docx,ppt,pptx",
                Description = "Các loại file được phép in"
            },
            new SystemConfig
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ConfigKey = "price_per_page",
                ConfigValue = "500",
                Description = "Giá mỗi trang in (VNĐ)"
            }
        );
        

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                StudentId = "SPSO001",
                Email = "spso@siu.edu.vn",
                FullName = "SPSO Administrator",
                Role = UserRole.SPSO,
                PageBalance = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
        

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                StudentId = "2211234",
                Email = "student@siu.edu.vn",
                FullName = "Nguyễn Văn A",
                Role = UserRole.Student,
                PageBalance = 100,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
        

        modelBuilder.Entity<Printer>().HasData(
            new Printer
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                PrinterCode = "PR001",
                Brand = "HP",
                Model = "LaserJet Pro M404dn",
                Description = "Máy in laser đen trắng tốc độ cao",
                Building = "H1",
                Room = "101",
                Status = PrinterStatus.Enabled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Printer
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                PrinterCode = "PR002",
                Brand = "Canon",
                Model = "imageCLASS LBP226dw",
                Description = "Máy in laser đen trắng",
                Building = "H2",
                Room = "205",
                Status = PrinterStatus.Enabled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Printer
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                PrinterCode = "PR003",
                Brand = "Epson",
                Model = "EcoTank L3250",
                Description = "Máy in phun màu đa năng",
                Building = "H6",
                Room = "302",
                Status = PrinterStatus.Enabled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
    }
}

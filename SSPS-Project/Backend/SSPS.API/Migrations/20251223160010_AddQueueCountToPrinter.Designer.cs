
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SSPS.API.Data;

#nullable disable

namespace SSPS.API.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20251223160010_AddQueueCountToPrinter")]
    partial class AddQueueCountToPrinter
    {

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("SSPS.API.Models.Entities.ActivityLog", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Action")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Details")
                        .HasColumnType("nvarchar(max)");

                    b.Property<Guid?>("EntityId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("EntityType")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("IpAddress")
                        .HasMaxLength(45)
                        .HasColumnType("nvarchar(45)");

                    b.Property<Guid?>("UserId")
                        .HasColumnType("uniqueidentifier");

                    b.HasKey("Id");

                    b.HasIndex("UserId");

                    b.ToTable("ActivityLogs");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.PageAllocation", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("AllocationDate")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("PagesAllocated")
                        .HasColumnType("int");

                    b.Property<string>("Semester")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<Guid>("UserId")
                        .HasColumnType("uniqueidentifier");

                    b.HasKey("Id");

                    b.HasIndex("UserId");

                    b.ToTable("PageAllocations");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.PagePurchase", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<decimal>("AmountPaid")
                        .HasColumnType("decimal(10,2)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("PagesPurchased")
                        .HasColumnType("int");

                    b.Property<string>("PaymentMethod")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<string>("TransactionId")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<Guid>("UserId")
                        .HasColumnType("uniqueidentifier");

                    b.HasKey("Id");

                    b.HasIndex("TransactionId")
                        .IsUnique()
                        .HasFilter("[TransactionId] IS NOT NULL");

                    b.HasIndex("UserId");

                    b.ToTable("PagePurchases");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.PrintJob", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime?>("CompletedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("Copies")
                        .HasColumnType("int");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("FileName")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<string>("FilePath")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<string>("FileType")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("PagesConsumed")
                        .HasColumnType("int");

                    b.Property<string>("PagesToPrint")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("PaperSize")
                        .HasColumnType("int");

                    b.Property<Guid>("PrinterId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<int>("Sides")
                        .HasColumnType("int");

                    b.Property<DateTime?>("StartedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<int>("TotalPages")
                        .HasColumnType("int");

                    b.Property<Guid>("UserId")
                        .HasColumnType("uniqueidentifier");

                    b.HasKey("Id");

                    b.HasIndex("PrinterId");

                    b.HasIndex("UserId");

                    b.ToTable("PrintJobs");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.Printer", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Brand")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Building")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Description")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Model")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("PrinterCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("QueueCount")
                        .HasColumnType("int");

                    b.Property<string>("Room")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.HasKey("Id");

                    b.HasIndex("PrinterCode")
                        .IsUnique();

                    b.ToTable("Printers");

                    b.HasData(
                        new
                        {
                            Id = new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                            Brand = "HP",
                            Building = "H1",
                            CreatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7607),
                            Description = "Máy in laser den tr?ng t?c d? cao",
                            Model = "LaserJet Pro M404dn",
                            PrinterCode = "PR001",
                            QueueCount = 0,
                            Room = "101",
                            Status = 0,
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7608)
                        },
                        new
                        {
                            Id = new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                            Brand = "Canon",
                            Building = "H2",
                            CreatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7618),
                            Description = "Máy in laser den tr?ng",
                            Model = "imageCLASS LBP226dw",
                            PrinterCode = "PR002",
                            QueueCount = 0,
                            Room = "205",
                            Status = 0,
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7618)
                        },
                        new
                        {
                            Id = new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                            Brand = "Epson",
                            Building = "H6",
                            CreatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7624),
                            Description = "Máy in phun màu da nang",
                            Model = "EcoTank L3250",
                            PrinterCode = "PR003",
                            QueueCount = 0,
                            Room = "302",
                            Status = 0,
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7624)
                        });
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.SystemConfig", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("ConfigKey")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("ConfigValue")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Description")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.Property<Guid?>("UpdatedBy")
                        .HasColumnType("uniqueidentifier");

                    b.HasKey("Id");

                    b.HasIndex("ConfigKey")
                        .IsUnique();

                    b.ToTable("SystemConfigs");

                    b.HasData(
                        new
                        {
                            Id = new Guid("11111111-1111-1111-1111-111111111111"),
                            ConfigKey = "default_pages_per_semester",
                            ConfigValue = "100",
                            Description = "S? trang m?c d?nh c?p cho sinh viên m?i h?c k?",
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7445)
                        },
                        new
                        {
                            Id = new Guid("22222222-2222-2222-2222-222222222222"),
                            ConfigKey = "allocation_date",
                            ConfigValue = "2025-01-15",
                            Description = "Ngày c?p phát trang in m?c d?nh",
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7460)
                        },
                        new
                        {
                            Id = new Guid("33333333-3333-3333-3333-333333333333"),
                            ConfigKey = "allowed_file_types",
                            ConfigValue = "pdf,doc,docx,ppt,pptx",
                            Description = "Các lo?i file du?c phép in",
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7463)
                        },
                        new
                        {
                            Id = new Guid("44444444-4444-4444-4444-444444444444"),
                            ConfigKey = "price_per_page",
                            ConfigValue = "500",
                            Description = "Giá m?i trang in (VNÐ)",
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7465)
                        });
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.SystemReport", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("GeneratedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Period")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("ReportData")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("ReportType")
                        .HasColumnType("int");

                    b.Property<int?>("TotalPagesPrinted")
                        .HasColumnType("int");

                    b.Property<int?>("TotalPrintJobs")
                        .HasColumnType("int");

                    b.Property<decimal?>("TotalRevenue")
                        .HasColumnType("decimal(12,2)");

                    b.HasKey("Id");

                    b.ToTable("SystemReports");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.User", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<int>("PageBalance")
                        .HasColumnType("int");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("Role")
                        .HasColumnType("int");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<string>("StudentId")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique();

                    b.HasIndex("StudentId")
                        .IsUnique();

                    b.ToTable("Users");

                    b.HasData(
                        new
                        {
                            Id = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                            CreatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7572),
                            Email = "spso@hcmut.edu.vn",
                            FullName = "SPSO Administrator",
                            PageBalance = 0,
                            PasswordHash = "",
                            Role = 1,
                            Status = 0,
                            StudentId = "SPSO001",
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7572)
                        },
                        new
                        {
                            Id = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                            CreatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7590),
                            Email = "student@hcmut.edu.vn",
                            FullName = "Nguy?n Van A",
                            PageBalance = 100,
                            PasswordHash = "",
                            Role = 0,
                            Status = 0,
                            StudentId = "2211234",
                            UpdatedAt = new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7591)
                        });
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.ActivityLog", b =>
                {
                    b.HasOne("SSPS.API.Models.Entities.User", "User")
                        .WithMany("ActivityLogs")
                        .HasForeignKey("UserId");

                    b.Navigation("User");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.PageAllocation", b =>
                {
                    b.HasOne("SSPS.API.Models.Entities.User", "User")
                        .WithMany("PageAllocations")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("User");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.PagePurchase", b =>
                {
                    b.HasOne("SSPS.API.Models.Entities.User", "User")
                        .WithMany("PagePurchases")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("User");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.PrintJob", b =>
                {
                    b.HasOne("SSPS.API.Models.Entities.Printer", "Printer")
                        .WithMany("PrintJobs")
                        .HasForeignKey("PrinterId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("SSPS.API.Models.Entities.User", "User")
                        .WithMany("PrintJobs")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Printer");

                    b.Navigation("User");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.Printer", b =>
                {
                    b.Navigation("PrintJobs");
                });

            modelBuilder.Entity("SSPS.API.Models.Entities.User", b =>
                {
                    b.Navigation("ActivityLogs");

                    b.Navigation("PageAllocations");

                    b.Navigation("PagePurchases");

                    b.Navigation("PrintJobs");
                });
#pragma warning restore 612, 618
        }
    }
}

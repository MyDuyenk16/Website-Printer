using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSPS.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPrinterCapabilities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SupportsA3",
                table: "Printers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SupportsColor",
                table: "Printers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedAt", "Description", "SupportsA3", "SupportsColor", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6037), "Máy in laser đen trắng tốc độ cao", true, false, new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6037) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "CreatedAt", "Description", "SupportsA3", "SupportsColor", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6041), "Máy in laser đen trắng", true, false, new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6042) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                columns: new[] { "CreatedAt", "Description", "SupportsA3", "SupportsColor", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6049), "Máy in phun màu đa năng", true, false, new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6049) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "Số trang mặc định cấp cho sinh viên mỗi học kỳ", new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(5904) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "Ngày cấp phát trang in mặc định", new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(5919) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "Các loại file được phép in", new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(5921) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "Giá mỗi trang in (VNĐ)", new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(5922) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "Email", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6000), "spso@siu.edu.vn", new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6001) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "Email", "FullName", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6021), "student@siu.edu.vn", "Nguyễn Văn A", new DateTime(2025, 12, 24, 8, 32, 41, 667, DateTimeKind.Utc).AddTicks(6021) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SupportsA3",
                table: "Printers");

            migrationBuilder.DropColumn(
                name: "SupportsColor",
                table: "Printers");

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedAt", "Description", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7607), "Máy in laser den tr?ng t?c d? cao", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7608) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "CreatedAt", "Description", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7618), "Máy in laser den tr?ng", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7618) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                columns: new[] { "CreatedAt", "Description", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7624), "Máy in phun màu da nang", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7624) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "S? trang m?c d?nh c?p cho sinh viên m?i h?c k?", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7445) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "Ngày c?p phát trang in m?c d?nh", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7460) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "Các lo?i file du?c phép in", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7463) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "Description", "UpdatedAt" },
                values: new object[] { "Giá m?i trang in (VNÐ)", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7465) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "Email", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7572), "spso@hcmut.edu.vn", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7572) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "Email", "FullName", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7590), "student@hcmut.edu.vn", "Nguy?n Van A", new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7591) });
        }
    }
}

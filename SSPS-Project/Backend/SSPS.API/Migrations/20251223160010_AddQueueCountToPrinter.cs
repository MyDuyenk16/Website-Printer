using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSPS.API.Migrations
{

    public partial class AddQueueCountToPrinter : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QueueCount",
                table: "Printers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedAt", "QueueCount", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7607), 0, new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7608) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "CreatedAt", "QueueCount", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7618), 0, new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7618) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                columns: new[] { "CreatedAt", "QueueCount", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7624), 0, new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7624) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7445));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7460));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7463));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7465));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7572), new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7572) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7590), new DateTime(2025, 12, 23, 16, 0, 9, 979, DateTimeKind.Utc).AddTicks(7591) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QueueCount",
                table: "Printers");

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7258), new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7259) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7263), new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7264) });

            migrationBuilder.UpdateData(
                table: "Printers",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7267), new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7268) });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7009));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7044));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7048));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "UpdatedAt",
                value: new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7050));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7220), new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7221) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7239), new DateTime(2025, 12, 23, 14, 11, 20, 369, DateTimeKind.Utc).AddTicks(7240) });
        }
    }
}

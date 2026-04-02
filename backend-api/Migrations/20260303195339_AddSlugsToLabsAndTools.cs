using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PentestHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSlugsToLabsAndTools : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Tools",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Labs",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 1,
                column: "Slug",
                value: "drop-table");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 2,
                column: "Slug",
                value: "net-crawl");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 3,
                column: "Slug",
                value: "cookie-jar");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 4,
                column: "Slug",
                value: "dig-deeper");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 5,
                column: "Slug",
                value: "golden-ticket");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 6,
                column: "Slug",
                value: "stack-smash");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 7,
                column: "Slug",
                value: "air-crack");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 8,
                column: "Slug",
                value: "broken-key");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 9,
                column: "Slug",
                value: "enigma");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 10,
                column: "Slug",
                value: "crack-me");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 11,
                column: "Slug",
                value: "calc");

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 12,
                column: "Slug",
                value: "cash-me");

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 19, 53, 39, 37, DateTimeKind.Utc).AddTicks(9639));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 19, 53, 39, 38, DateTimeKind.Utc).AddTicks(148));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 19, 53, 39, 38, DateTimeKind.Utc).AddTicks(149));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 19, 53, 39, 38, DateTimeKind.Utc).AddTicks(150));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 19, 53, 39, 38, DateTimeKind.Utc).AddTicks(151));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 19, 53, 39, 38, DateTimeKind.Utc).AddTicks(152));

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 1,
                column: "Slug",
                value: "nmap");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 2,
                column: "Slug",
                value: "sqlmap");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 3,
                column: "Slug",
                value: "ffuf");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 5,
                column: "Slug",
                value: "dalfox");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 6,
                column: "Slug",
                value: "whatweb");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 7,
                column: "Slug",
                value: "dig");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 8,
                column: "Slug",
                value: "dnsrecon");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 9,
                column: "Slug",
                value: "testssl");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 10,
                column: "Slug",
                value: "subfinder");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 11,
                column: "Slug",
                value: "amass");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 12,
                column: "Slug",
                value: "theharvester");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 13,
                column: "Slug",
                value: "john");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 14,
                column: "Slug",
                value: "jwt-analyzer");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 15,
                column: "Slug",
                value: "crypto-toolkit");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 16,
                column: "Slug",
                value: "strings");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 17,
                column: "Slug",
                value: "exiftool");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 18,
                column: "Slug",
                value: "file-signature");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 19,
                column: "Slug",
                value: "entropy-analyzer");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 20,
                column: "Slug",
                value: "pe-analyzer");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 21,
                column: "Slug",
                value: "openapi-parser");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 22,
                column: "Slug",
                value: "graphql-checker");

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 23,
                column: "Slug",
                value: "trivy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Tools");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Labs");

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 18, 27, 53, 259, DateTimeKind.Utc).AddTicks(7646));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 18, 27, 53, 259, DateTimeKind.Utc).AddTicks(8018));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 18, 27, 53, 259, DateTimeKind.Utc).AddTicks(8019));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 18, 27, 53, 259, DateTimeKind.Utc).AddTicks(8020));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 18, 27, 53, 259, DateTimeKind.Utc).AddTicks(8021));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 18, 27, 53, 259, DateTimeKind.Utc).AddTicks(8022));
        }
    }
}

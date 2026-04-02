using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PentestHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddOnboardingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFirstTimeUser",
                table: "Users",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DurationMinutes",
                table: "Labs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GlobalTargetWhitelist",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Domain = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AddedByUserId = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalTargetWhitelist", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GlobalTargetWhitelist_Users_AddedByUserId",
                        column: x => x.AddedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PolicyConsents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PolicyVersion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AcceptedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IpAddress = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserAgent = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyConsents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PolicyConsents_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "GlobalTargetWhitelist",
                columns: new[] { "Id", "AddedByUserId", "CreatedAt", "Domain", "IsActive", "Reason" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "scanme.nmap.org", true, "Official Nmap test target" },
                    { 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "testphp.vulnweb.com", true, "Acunetix test vulnerable site" },
                    { 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "juice-shop.herokuapp.com", true, "OWASP Juice Shop" },
                    { 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "demo.testfire.net", true, "IBM test vulnerable site" },
                    { 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "hackthebox.com", true, "Hack The Box platform" },
                    { 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tryhackme.com", true, "TryHackMe platform" }
                });

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 1,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 2,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 3,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 4,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 5,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 6,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 7,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 8,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 9,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 10,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 11,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 12,
                column: "DurationMinutes",
                value: null);

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 2, 49, 4, 430, DateTimeKind.Utc).AddTicks(8111));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 2, 49, 4, 430, DateTimeKind.Utc).AddTicks(8489));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 2, 49, 4, 430, DateTimeKind.Utc).AddTicks(8490));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 2, 49, 4, 430, DateTimeKind.Utc).AddTicks(8490));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 2, 49, 4, 430, DateTimeKind.Utc).AddTicks(8491));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 2, 49, 4, 430, DateTimeKind.Utc).AddTicks(8492));

            migrationBuilder.CreateIndex(
                name: "IX_GlobalTargetWhitelist_AddedByUserId",
                table: "GlobalTargetWhitelist",
                column: "AddedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalTargetWhitelist_Domain",
                table: "GlobalTargetWhitelist",
                column: "Domain",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PolicyConsents_UserId",
                table: "PolicyConsents",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GlobalTargetWhitelist");

            migrationBuilder.DropTable(
                name: "PolicyConsents");

            migrationBuilder.DropColumn(
                name: "IsFirstTimeUser",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DurationMinutes",
                table: "Labs");

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 2, 28, 3, 51, 35, 22, DateTimeKind.Utc).AddTicks(6134));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 2, 28, 3, 51, 35, 22, DateTimeKind.Utc).AddTicks(6609));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 2, 28, 3, 51, 35, 22, DateTimeKind.Utc).AddTicks(6610));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 2, 28, 3, 51, 35, 22, DateTimeKind.Utc).AddTicks(6611));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 2, 28, 3, 51, 35, 22, DateTimeKind.Utc).AddTicks(6612));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 2, 28, 3, 51, 35, 22, DateTimeKind.Utc).AddTicks(6613));
        }
    }
}

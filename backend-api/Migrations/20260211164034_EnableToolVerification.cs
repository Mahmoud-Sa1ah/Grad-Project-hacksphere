using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PentestHub.API.Migrations
{
    /// <inheritdoc />
    public partial class EnableToolVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 1,
                column: "RequiresDomainVerification",
                value: true);

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 8,
                column: "RequiresDomainVerification",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 1,
                column: "RequiresDomainVerification",
                value: false);

            migrationBuilder.UpdateData(
                table: "Tools",
                keyColumn: "ToolId",
                keyValue: 8,
                column: "RequiresDomainVerification",
                value: false);
        }
    }
}

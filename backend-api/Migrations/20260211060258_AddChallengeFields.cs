using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PentestHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddChallengeFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add only the new challenge-specific columns to Labs
            migrationBuilder.AddColumn<string>(
                name: "ChallengeType",
                table: "Labs",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DownloadPath",
                table: "Labs",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Flag",
                table: "Labs",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            // Insert the two new challenge labs
            migrationBuilder.InsertData(
                table: "Labs",
                columns: new[] { "LabId", "Category", "ChallengeType", "ContainerPort", "Description", "Difficulty", "DockerImage", "DownloadPath", "Flag", "LabType", "Points", "Title" },
                values: new object[,]
                {
                    { 11, "Reverse Engineering", "download", null, "Download the challenge binary and reverse engineer it to find the hidden flag.\n\nThis is a classic reverse engineering challenge — analyze the executable, understand its logic, and extract the flag.\n\nFlag format: HackSphere{.....}", "Intermediate", null, "challenge-containerized/Reverse/calc.7z", "HackSphere{Ha@ck_The_3ky_reverse}", "Reverse", 30, "calc" },
                    { 12, "Web Security", "container", 80, "Start the challenge machine and navigate to the provided IP address in your browser. Explore the web application, find the vulnerability, and capture the flag.\n\nThis is a web exploitation challenge — look for common web vulnerabilities and exploit them to extract the flag.\n\nFlag format: HackSphere{.....}", "Intermediate", "hacksphere-cashme", null, "HackSphere{Ha@ck_The_3ky_web}", "Web", 30, "cash me" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Labs",
                keyColumn: "LabId",
                keyValue: 12);

            migrationBuilder.DropColumn(
                name: "ChallengeType",
                table: "Labs");

            migrationBuilder.DropColumn(
                name: "DownloadPath",
                table: "Labs");

            migrationBuilder.DropColumn(
                name: "Flag",
                table: "Labs");
        }
    }
}

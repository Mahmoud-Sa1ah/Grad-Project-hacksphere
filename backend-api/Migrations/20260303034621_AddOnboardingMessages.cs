using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PentestHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddOnboardingMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OnboardingMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ToolName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WelcomeText = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MediaUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    StepsJson = table.Column<string>(type: "TEXT", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnboardingMessages", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "OnboardingMessages",
                columns: new[] { "Id", "MediaUrl", "StepsJson", "ToolName", "WelcomeText" },
                values: new object[,]
                {
                    { 1, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0639\\u0646\\u0648\\u0627\\u0646 \\u0627\\u0644\\u0647\\u062F\\u0641 \\u0647\\u0646\\u0627 \\u2014 \\u0645\\u062B\\u0627\\u0644: scanme.nmap.org \\u0623\\u0648 \\u0623\\u064A IP \\u062A\\u0631\\u064A\\u062F \\u0641\\u062D\\u0635\\u0647.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Safe Mode \\u0644\\u0644\\u062A\\u062F\\u0631\\u064A\\u0628 \\u0639\\u0644\\u0649 \\u0645\\u062E\\u062A\\u0628\\u0631\\u0627\\u062A CTF\\u060C \\u0623\\u0648 Verified Mode \\u0644\\u0641\\u062D\\u0635 \\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u062D\\u0642\\u064A\\u0642\\u064A\\u0629 \\u062A\\u0645\\u0644\\u0643\\u0647\\u0627.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u0644\\u0644\\u0628\\u062F\\u0627\\u064A\\u0629 \\u0627\\u0644\\u0633\\u0631\\u064A\\u0639\\u0629\\u060C Deep \\u0644\\u0644\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0645\\u062A\\u0642\\u062F\\u0645 \\u0645\\u0639 \\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u0627\\u0644\\u062E\\u062F\\u0645\\u0627\\u062A \\u0648\\u0627\\u0644\\u0625\\u0635\\u062F\\u0627\\u0631\\u0627\\u062A.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"\\u0628\\u0639\\u062F \\u0627\\u0644\\u0641\\u062D\\u0635\\u060C \\u0633\\u064A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u062A\\u062D\\u0644\\u064A\\u0644 \\u0630\\u0643\\u064A \\u0645\\u0646 Gemini AI \\u0644\\u0646\\u062A\\u0627\\u0626\\u062C\\u0643 \\u0645\\u0639 \\u062A\\u0648\\u0635\\u064A\\u0627\\u062A \\u0623\\u0645\\u0646\\u064A\\u0629.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u062C\\u0627\\u0647\\u0632\\u061F \\u0627\\u0636\\u063A\\u0637 Launch Operation \\u0644\\u0628\\u062F\\u0621 \\u0627\\u0644\\u0641\\u062D\\u0635! \\u064A\\u0645\\u0643\\u0646\\u0643 \\u0625\\u064A\\u0642\\u0627\\u0641\\u0647 \\u0641\\u064A \\u0623\\u064A \\u0648\\u0642\\u062A.\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0627\\u0644\\u0646\\u062A\\u0627\\u0626\\u062C \\u0633\\u062A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629 \\u0641\\u064A \\u0627\\u0644\\u0628\\u062B \\u0627\\u0644\\u0645\\u0628\\u0627\\u0634\\u0631 \\u2014 \\u0643\\u0623\\u0646\\u0643 \\u062A\\u0633\\u062A\\u062E\\u062F\\u0645 Terminal \\u062D\\u0642\\u064A\\u0642\\u064A!\"}]", "Nmap", "أهلاً بك في Nmap! أقوى أداة لفحص الشبكات واكتشاف المنافذ المفتوحة." },
                    { 2, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0631\\u0627\\u0628\\u0637 \\u0627\\u0644\\u0635\\u0641\\u062D\\u0629 \\u0627\\u0644\\u0645\\u064F\\u0635\\u0627\\u0628\\u0629 \\u0647\\u0646\\u0627 \\u2014 \\u0645\\u062B\\u0627\\u0644: http://testphp.vulnweb.com/listproducts.php?cat=1\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"\\u0627\\u0633\\u062A\\u062E\\u062F\\u0645 Safe Mode \\u0644\\u0644\\u062A\\u062F\\u0631\\u064A\\u0628\\u060C \\u0623\\u0648 Verified \\u0644\\u0627\\u062E\\u062A\\u0628\\u0627\\u0631 \\u0645\\u0648\\u0627\\u0642\\u0639 \\u062A\\u0645\\u0644\\u0643\\u0647\\u0627 \\u0648\\u062A\\u062D\\u0642\\u0642\\u062A \\u0645\\u0646\\u0647\\u0627.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0643\\u0641\\u064A \\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u0645\\u0639\\u0638\\u0645 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A. Deep \\u064A\\u0633\\u062A\\u062E\\u062F\\u0645 \\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0645\\u062A\\u0642\\u062F\\u0645\\u0629 \\u0648\\u0623\\u0628\\u0637\\u0623.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0642\\u0627\\u0639\\u062F\\u0629 \\u0627\\u0644\\u0628\\u064A\\u0627\\u0646\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u0634\\u0631\\u062D \\u0644\\u0643 \\u062E\\u0637\\u0648\\u0631\\u0629 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0629 \\u0648\\u0643\\u064A\\u0641\\u064A\\u0629 \\u0625\\u0635\\u0644\\u0627\\u062D\\u0647\\u0627.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0648\\u0633\\u064A\\u0628\\u062F\\u0623 SQLMap \\u0628\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0631\\u0627\\u0628\\u0637 \\u062A\\u0644\\u0642\\u0627\\u0626\\u064A\\u0627\\u064B \\u2014 \\u0627\\u062A\\u0631\\u0643 \\u0627\\u0644\\u0628\\u0627\\u0642\\u064A \\u0644\\u0647!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0634\\u0627\\u0647\\u062F SQLMap \\u0648\\u0647\\u0648 \\u064A\\u062E\\u062A\\u0628\\u0631 \\u0643\\u0644 Payload \\u0648\\u064A\\u0643\\u062A\\u0634\\u0641 \\u0646\\u0648\\u0639 \\u0642\\u0627\\u0639\\u062F\\u0629 \\u0627\\u0644\\u0628\\u064A\\u0627\\u0646\\u0627\\u062A \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629.\"}]", "SQLMap", "مرحباً بك في SQLMap! الأداة التلقائية لاكتشاف واستغلال ثغرات SQL Injection." },
                    { 3, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0644\\u0631\\u0627\\u0628\\u0637 \\u0645\\u0639 \\u0643\\u0644\\u0645\\u0629 FUZZ \\u2014 \\u0645\\u062B\\u0627\\u0644: http://target.com/FUZZ \\u2014 ffuf \\u0633\\u064A\\u0633\\u062A\\u0628\\u062F\\u0644 FUZZ \\u0628\\u0643\\u0644 \\u0643\\u0644\\u0645\\u0629 \\u0645\\u0646 \\u0627\\u0644\\u0642\\u0627\\u0626\\u0645\\u0629.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Safe Mode \\u0644\\u0644\\u0645\\u062E\\u062A\\u0628\\u0631\\u0627\\u062A\\u060C Verified \\u0644\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u062D\\u0642\\u064A\\u0642\\u064A\\u0629 \\u0627\\u0644\\u062A\\u064A \\u062A\\u062D\\u0642\\u0642\\u062A \\u0645\\u0646 \\u0645\\u0644\\u0643\\u064A\\u062A\\u0647\\u0627.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0633\\u062A\\u062E\\u062F\\u0645 \\u0642\\u0627\\u0626\\u0645\\u0629 \\u0643\\u0644\\u0645\\u0627\\u062A \\u0623\\u0633\\u0627\\u0633\\u064A\\u0629. \\u064A\\u0645\\u0643\\u0646\\u0643 \\u062A\\u063A\\u064A\\u064A\\u0631 \\u0627\\u0644\\u0625\\u0639\\u062F\\u0627\\u062F\\u0627\\u062A \\u062D\\u0633\\u0628 \\u0627\\u0644\\u062D\\u0627\\u062C\\u0629.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0627\\u0644\\u0645\\u0633\\u0627\\u0631\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u062E\\u0628\\u0631\\u0643 \\u0623\\u064A\\u0647\\u0627 \\u0627\\u0644\\u0623\\u0647\\u0645 \\u0648\\u0623\\u064A\\u0647\\u0627 \\u0642\\u062F \\u064A\\u062D\\u062A\\u0648\\u064A \\u062B\\u063A\\u0631\\u0627\\u062A.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u2014 ffuf \\u0633\\u064A\\u0628\\u062F\\u0623 \\u0628\\u0633\\u0631\\u0639\\u0629 \\u0639\\u0627\\u0644\\u064A\\u0629! \\u0627\\u0644\\u0642\\u0627\\u0626\\u0645\\u0629 \\u0645\\u062D\\u0645\\u0644\\u0629 \\u0645\\u0633\\u0628\\u0642\\u0627\\u064B.\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0627\\u0644\\u0646\\u062A\\u0627\\u0626\\u062C \\u0633\\u062A\\u0638\\u0647\\u0631 \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629 \\u2014 \\u0643\\u0644 \\u0645\\u0633\\u0627\\u0631 \\u0645\\u0643\\u062A\\u0634\\u0641 \\u0645\\u0639 \\u062D\\u062C\\u0645 \\u0627\\u0644\\u0627\\u0633\\u062A\\u062C\\u0627\\u0628\\u0629 \\u0648\\u0643\\u0648\\u062F HTTP.\"}]", "ffuf", "أهلاً بك في ffuf! أسرع أداة لاكتشاف الملفات والمجلدات المخفية." },
                    { 4, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0631\\u0627\\u0628\\u0637 \\u0627\\u0644\\u0635\\u0641\\u062D\\u0629 \\u0627\\u0644\\u062A\\u064A \\u062A\\u0642\\u0628\\u0644 \\u0645\\u062F\\u062E\\u0644\\u0627\\u062A \\u2014 \\u0645\\u062B\\u0627\\u0644: http://target.com/search?q=test\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"\\u0627\\u062E\\u062A\\u0631 \\u0627\\u0644\\u0648\\u0636\\u0639 \\u0627\\u0644\\u0645\\u0646\\u0627\\u0633\\u0628 \\u062D\\u0633\\u0628 \\u0627\\u0644\\u0647\\u062F\\u0641: \\u062A\\u062F\\u0631\\u064A\\u0628 \\u0623\\u0648 \\u0645\\u0648\\u0642\\u0639 \\u062D\\u0642\\u064A\\u0642\\u064A.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u063A\\u0637\\u064A \\u0623\\u0646\\u0648\\u0627\\u0639 XSS \\u0627\\u0644\\u0631\\u0626\\u064A\\u0633\\u064A\\u0629 \\u2014 Reflected \\u0648 Stored.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u0634\\u0631\\u062D \\u0646\\u0648\\u0639 XSS \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641 \\u0648\\u0643\\u064A\\u0641\\u064A\\u0629 \\u0627\\u0633\\u062A\\u063A\\u0644\\u0627\\u0644\\u0647 \\u0648\\u062D\\u0645\\u0627\\u064A\\u062A\\u0647.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0648\\u0633\\u064A\\u062E\\u062A\\u0628\\u0631 Dalfox \\u0643\\u0644 \\u0646\\u0642\\u0627\\u0637 \\u0627\\u0644\\u0625\\u062F\\u062E\\u0627\\u0644 \\u062A\\u0644\\u0642\\u0627\\u0626\\u064A\\u0627\\u064B!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0634\\u0627\\u0647\\u062F \\u0627\\u0644\\u0640 Payloads \\u0627\\u0644\\u062A\\u064A \\u0646\\u062C\\u062D\\u062A \\u0648\\u0627\\u0644\\u062A\\u064A \\u0641\\u0634\\u0644\\u062A \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629 \\u0647\\u0646\\u0627.\"}]", "Dalfox", "مرحباً بك في Dalfox! أداة متقدمة لاكتشاف ثغرات XSS." },
                    { 5, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0631\\u0627\\u0628\\u0637 \\u0627\\u0644\\u0645\\u0648\\u0642\\u0639 \\u0644\\u0645\\u0639\\u0631\\u0641\\u0629 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0627\\u0644\\u0645\\u0633\\u062A\\u062E\\u062F\\u0645\\u0629 \\u2014 CMS, Framework, Server, etc.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"WhatWeb \\u0623\\u062F\\u0627\\u0629 \\u0627\\u0633\\u062A\\u0637\\u0644\\u0627\\u0639 \\u0633\\u0644\\u0628\\u064A\\u0629 \\u2014 \\u0622\\u0645\\u0646\\u0629 \\u0644\\u0644\\u0627\\u0633\\u062A\\u062E\\u062F\\u0627\\u0645 \\u0641\\u064A \\u0645\\u0639\\u0638\\u0645 \\u0627\\u0644\\u062D\\u0627\\u0644\\u0627\\u062A.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0643\\u0641\\u064A \\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u0645\\u0639\\u0638\\u0645 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0628\\u0633\\u0631\\u0639\\u0629.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u062E\\u0628\\u0631\\u0643 \\u0628\\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0627\\u0644\\u0645\\u0639\\u0631\\u0648\\u0641\\u0629 \\u0644\\u0643\\u0644 \\u0625\\u0635\\u062F\\u0627\\u0631.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0628\\u062F\\u0621 \\u0627\\u0644\\u0641\\u062D\\u0635 \\u2014 \\u0627\\u0644\\u0646\\u062A\\u0627\\u0626\\u062C \\u0633\\u0631\\u064A\\u0639\\u0629 \\u062C\\u062F\\u0627\\u064B!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0634\\u0627\\u0647\\u062F \\u0643\\u0644 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0645\\u0639 \\u062A\\u0641\\u0627\\u0635\\u064A\\u0644 \\u0627\\u0644\\u0625\\u0635\\u062F\\u0627\\u0631\\u0627\\u062A.\"}]", "WhatWeb", "أهلاً بك في WhatWeb! أداة لاكتشاف التقنيات المستخدمة في أي موقع." },
                    { 6, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0633\\u0645 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642 \\u2014 \\u0645\\u062B\\u0627\\u0644: example.com \\u2014 \\u0644\\u0641\\u062D\\u0635 \\u0633\\u062C\\u0644\\u0627\\u062A DNS \\u0627\\u0644\\u062E\\u0627\\u0635\\u0629 \\u0628\\u0647.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"dig \\u0623\\u062F\\u0627\\u0629 \\u0627\\u0633\\u062A\\u0639\\u0644\\u0627\\u0645 DNS \\u0639\\u0627\\u0645\\u0629 \\u2014 \\u0622\\u0645\\u0646\\u0629 \\u062A\\u0645\\u0627\\u0645\\u0627\\u064B \\u0644\\u0644\\u0627\\u0633\\u062A\\u062E\\u062F\\u0627\\u0645.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0639\\u0631\\u0636 \\u0633\\u062C\\u0644\\u0627\\u062A A. \\u064A\\u0645\\u0643\\u0646\\u0643 \\u062A\\u063A\\u064A\\u064A\\u0631 \\u0627\\u0644\\u0625\\u0639\\u062F\\u0627\\u062F\\u0627\\u062A \\u0644\\u0639\\u0631\\u0636 MX, NS, TXT \\u0648\\u063A\\u064A\\u0631\\u0647\\u0627.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0633\\u062C\\u0644\\u0627\\u062A DNS \\u0648\\u064A\\u0643\\u0634\\u0641 \\u0623\\u064A \\u0625\\u0639\\u062F\\u0627\\u062F\\u0627\\u062A \\u063A\\u064A\\u0631 \\u0622\\u0645\\u0646\\u0629.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0644\\u062D\\u0635\\u0648\\u0644 \\u0639\\u0644\\u0649 \\u0646\\u062A\\u0627\\u0626\\u062C DNS \\u0641\\u0648\\u0631\\u064A\\u0629!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0638\\u0647\\u0631 \\u0633\\u062C\\u0644\\u0627\\u062A DNS \\u0643\\u0627\\u0645\\u0644\\u0629 \\u0645\\u0639 TTL \\u0648\\u0623\\u0646\\u0648\\u0627\\u0639 \\u0627\\u0644\\u0633\\u062C\\u0644\\u0627\\u062A.\"}]", "dig", "مرحباً بك في dig! أداة لفحص سجلات DNS." },
                    { 7, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642 \\u0627\\u0644\\u0631\\u0626\\u064A\\u0633\\u064A \\u2014 \\u0645\\u062B\\u0627\\u0644: example.com \\u2014 \\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u062C\\u0645\\u064A\\u0639 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u0641\\u0631\\u0639\\u064A\\u0629.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Subfinder \\u064A\\u0639\\u0645\\u0644 \\u0628\\u0634\\u0643\\u0644 \\u0633\\u0644\\u0628\\u064A \\u2014 \\u0644\\u0627 \\u064A\\u062A\\u0635\\u0644 \\u0628\\u0627\\u0644\\u0647\\u062F\\u0641 \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0633\\u062A\\u062E\\u062F\\u0645 \\u062C\\u0645\\u064A\\u0639 \\u0627\\u0644\\u0645\\u0635\\u0627\\u062F\\u0631 \\u0627\\u0644\\u0645\\u062A\\u0627\\u062D\\u0629.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u062D\\u062F\\u062F \\u0627\\u0644\\u0623\\u0647\\u062F\\u0627\\u0641 \\u0627\\u0644\\u0623\\u0643\\u062B\\u0631 \\u0623\\u0647\\u0645\\u064A\\u0629.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0628\\u062F\\u0621 \\u0627\\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0642\\u0627\\u0626\\u0645\\u0629 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u0641\\u0631\\u0639\\u064A\\u0629 \\u0633\\u062A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u0648\\u0627\\u062D\\u062F\\u0629 \\u062A\\u0644\\u0648 \\u0627\\u0644\\u0623\\u062E\\u0631\\u0649.\"}]", "Subfinder", "أهلاً بك في Subfinder! أداة لاكتشاف النطاقات الفرعية بشكل سلبي." },
                    { 8, null, "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0633\\u0645 \\u0635\\u0648\\u0631\\u0629 Docker \\u2014 \\u0645\\u062B\\u0627\\u0644: nginx:latest \\u2014 \\u0644\\u0641\\u062D\\u0635 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0641\\u064A\\u0647\\u0627.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Trivy \\u064A\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0635\\u0648\\u0631 \\u0645\\u062D\\u0644\\u064A\\u0627\\u064B \\u2014 \\u0622\\u0645\\u0646 \\u062A\\u0645\\u0627\\u0645\\u0627\\u064B.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0641\\u062D\\u0635 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0627\\u0644\\u0645\\u0639\\u0631\\u0648\\u0641\\u0629 CVEs \\u0641\\u064A \\u062C\\u0645\\u064A\\u0639 \\u0627\\u0644\\u062D\\u0632\\u0645.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u0644\\u062E\\u0635 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0627\\u0644\\u062D\\u0631\\u062C\\u0629 \\u0648\\u064A\\u0642\\u062A\\u0631\\u062D \\u0628\\u062F\\u0627\\u0626\\u0644 \\u0622\\u0645\\u0646\\u0629 \\u0644\\u0644\\u0635\\u0648\\u0631.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0635\\u0648\\u0631\\u0629!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u062C\\u062F\\u0648\\u0644 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0633\\u064A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u0645\\u0639 \\u0645\\u0633\\u062A\\u0648\\u0649 \\u0627\\u0644\\u062E\\u0637\\u0648\\u0631\\u0629 \\u0644\\u0643\\u0644 \\u0648\\u0627\\u062D\\u062F\\u0629.\"}]", "Trivy", "مرحباً بك في Trivy! أداة لفحص صور Docker عن ثغرات أمنية." }
                });

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 3, 46, 21, 143, DateTimeKind.Utc).AddTicks(6679));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 3, 46, 21, 143, DateTimeKind.Utc).AddTicks(7037));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 3, 46, 21, 143, DateTimeKind.Utc).AddTicks(7038));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 3, 46, 21, 143, DateTimeKind.Utc).AddTicks(7039));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 3, 46, 21, 143, DateTimeKind.Utc).AddTicks(7039));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 3, 46, 21, 143, DateTimeKind.Utc).AddTicks(7040));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OnboardingMessages");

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
        }
    }
}

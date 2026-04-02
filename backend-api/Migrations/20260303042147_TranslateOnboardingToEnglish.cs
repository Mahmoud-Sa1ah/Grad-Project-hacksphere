using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PentestHub.API.Migrations
{
    /// <inheritdoc />
    public partial class TranslateOnboardingToEnglish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the target address here \\u2014 for example: scanme.nmap.org or any IP you want to scan.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"Use Safe Mode for training on CTF labs, or Verified Mode to scan real domains you own.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default for a quick start, Deep for an advanced scan with service and version detection.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"After the scan, an intelligent analysis of your results from Gemini AI will appear here with security recommendations.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Ready? Click Launch Operation to start the scan! You can stop it at any time.\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"The results will stream here directly in real-time \\u2014 just like using a real Terminal!\"}]", "Welcome to Nmap! The most powerful tool for network discovery and security auditing." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the vulnerable page URL here \\u2014 example: http://testphp.vulnweb.com/listproducts.php?cat=1\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"Use Safe Mode for training, or Verified to test sites you own and have verified.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default is enough to discover most vulnerabilities. Deep uses advanced techniques and is slower.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"AI will analyze the discovered database and explain the severity of the vulnerability and how to fix it.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Click Launch and SQLMap will start scanning the URL automatically \\u2014 leave the rest to it!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"You will see SQLMap testing each Payload and discovering the database type directly.\"}]", "Welcome to SQLMap! The automatic tool for detecting and exploiting SQL Injection vulnerabilities." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the URL with the word FUZZ \\u2014 example: http://target.com/FUZZ \\u2014 ffuf will replace FUZZ with each word from the list.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"Safe Mode for labs, Verified for real domains you have verified ownership of.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default uses a basic wordlist. You can change the settings as needed.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"AI will analyze the discovered paths and tell you which are the most important and which might contain vulnerabilities.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Click Launch \\u2014 ffuf will start at high speed! The wordlist is pre-loaded.\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"The results will appear directly \\u2014 each discovered path with its response size and HTTP code.\"}]", "Welcome to ffuf! The fastest tool for discovering hidden files and directories." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the URL of the page that accepts inputs \\u2014 example: http://target.com/search?q=test\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"Choose the appropriate mode based on the target: training or a real site.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default covers the main XSS types \\u2014 Reflected and Stored.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"AI will explain the type of XSS discovered, how to exploit it, and how to protect against it.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Click Launch and Dalfox will test all entry points automatically!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"You will see the successful and failed Payloads directly here.\"}]", "Welcome to Dalfox! An advanced tool for discovering XSS vulnerabilities." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the website URL to find out the technologies used \\u2014 CMS, Framework, Server, etc.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"WhatWeb is a passive reconnaissance tool \\u2014 safe to use in most cases.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default is enough to discover most technologies quickly.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"AI will analyze the discovered technologies and tell you about known vulnerabilities for each version.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Click Launch to start the scan \\u2014 results are very fast!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"You will see all discovered technologies with version details.\"}]", "Welcome to WhatWeb! A tool for discovering the technologies used on any website." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the domain name \\u2014 example: example.com \\u2014 to check its DNS records.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"dig is a public DNS query tool \\u2014 completely safe to use.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default shows A records. You can change the settings to view MX, NS, TXT, and others.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"AI will analyze the DNS records and detect any insecure configurations.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Click Launch to get instant DNS results!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"The full DNS records will appear with TTL and record types.\"}]", "Welcome to dig! A tool for querying DNS records." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the main domain \\u2014 example: example.com \\u2014 to discover all subdomains.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"Subfinder works passively \\u2014 it does not connect to the target directly.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default uses all available sources.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"AI will analyze the discovered subdomains and identify the most important targets.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Click Launch to start the discovery!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"The list of subdomains will appear here one by one.\"}]", "Welcome to Subfinder! A tool for passively discovering subdomains." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF Target\",\"Message\":\"Enter the Docker image name \\u2014 example: nginx:latest \\u2014 to scan it for vulnerabilities.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F Security Mode\",\"Message\":\"Trivy scans images locally \\u2014 completely safe to use.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB Scan Profile\",\"Message\":\"Default scans for known CVE vulnerabilities in all packages.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 AI Analysis\",\"Message\":\"AI will summarize critical vulnerabilities and suggest safe alternative images.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 Launch\",\"Message\":\"Click Launch to scan the image!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB Console\",\"Message\":\"The vulnerability table will appear here with the severity level for each one.\"}]", "Welcome to Trivy! A tool for scanning Docker images for security vulnerabilities." });

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 4, 21, 46, 849, DateTimeKind.Utc).AddTicks(2592));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 4, 21, 46, 849, DateTimeKind.Utc).AddTicks(2991));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 4, 21, 46, 849, DateTimeKind.Utc).AddTicks(2992));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 4, 21, 46, 849, DateTimeKind.Utc).AddTicks(2993));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 4, 21, 46, 849, DateTimeKind.Utc).AddTicks(2995));

            migrationBuilder.UpdateData(
                table: "SystemSettings",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 3, 4, 21, 46, 849, DateTimeKind.Utc).AddTicks(2995));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0639\\u0646\\u0648\\u0627\\u0646 \\u0627\\u0644\\u0647\\u062F\\u0641 \\u0647\\u0646\\u0627 \\u2014 \\u0645\\u062B\\u0627\\u0644: scanme.nmap.org \\u0623\\u0648 \\u0623\\u064A IP \\u062A\\u0631\\u064A\\u062F \\u0641\\u062D\\u0635\\u0647.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Safe Mode \\u0644\\u0644\\u062A\\u062F\\u0631\\u064A\\u0628 \\u0639\\u0644\\u0649 \\u0645\\u062E\\u062A\\u0628\\u0631\\u0627\\u062A CTF\\u060C \\u0623\\u0648 Verified Mode \\u0644\\u0641\\u062D\\u0635 \\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u062D\\u0642\\u064A\\u0642\\u064A\\u0629 \\u062A\\u0645\\u0644\\u0643\\u0647\\u0627.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u0644\\u0644\\u0628\\u062F\\u0627\\u064A\\u0629 \\u0627\\u0644\\u0633\\u0631\\u064A\\u0639\\u0629\\u060C Deep \\u0644\\u0644\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0645\\u062A\\u0642\\u062F\\u0645 \\u0645\\u0639 \\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u0627\\u0644\\u062E\\u062F\\u0645\\u0627\\u062A \\u0648\\u0627\\u0644\\u0625\\u0635\\u062F\\u0627\\u0631\\u0627\\u062A.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"\\u0628\\u0639\\u062F \\u0627\\u0644\\u0641\\u062D\\u0635\\u060C \\u0633\\u064A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u062A\\u062D\\u0644\\u064A\\u0644 \\u0630\\u0643\\u064A \\u0645\\u0646 Gemini AI \\u0644\\u0646\\u062A\\u0627\\u0626\\u062C\\u0643 \\u0645\\u0639 \\u062A\\u0648\\u0635\\u064A\\u0627\\u062A \\u0623\\u0645\\u0646\\u064A\\u0629.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u062C\\u0627\\u0647\\u0632\\u061F \\u0627\\u0636\\u063A\\u0637 Launch Operation \\u0644\\u0628\\u062F\\u0621 \\u0627\\u0644\\u0641\\u062D\\u0635! \\u064A\\u0645\\u0643\\u0646\\u0643 \\u0625\\u064A\\u0642\\u0627\\u0641\\u0647 \\u0641\\u064A \\u0623\\u064A \\u0648\\u0642\\u062A.\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0627\\u0644\\u0646\\u062A\\u0627\\u0626\\u062C \\u0633\\u062A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629 \\u0641\\u064A \\u0627\\u0644\\u0628\\u062B \\u0627\\u0644\\u0645\\u0628\\u0627\\u0634\\u0631 \\u2014 \\u0643\\u0623\\u0646\\u0643 \\u062A\\u0633\\u062A\\u062E\\u062F\\u0645 Terminal \\u062D\\u0642\\u064A\\u0642\\u064A!\"}]", "أهلاً بك في Nmap! أقوى أداة لفحص الشبكات واكتشاف المنافذ المفتوحة." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0631\\u0627\\u0628\\u0637 \\u0627\\u0644\\u0635\\u0641\\u062D\\u0629 \\u0627\\u0644\\u0645\\u064F\\u0635\\u0627\\u0628\\u0629 \\u0647\\u0646\\u0627 \\u2014 \\u0645\\u062B\\u0627\\u0644: http://testphp.vulnweb.com/listproducts.php?cat=1\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"\\u0627\\u0633\\u062A\\u062E\\u062F\\u0645 Safe Mode \\u0644\\u0644\\u062A\\u062F\\u0631\\u064A\\u0628\\u060C \\u0623\\u0648 Verified \\u0644\\u0627\\u062E\\u062A\\u0628\\u0627\\u0631 \\u0645\\u0648\\u0627\\u0642\\u0639 \\u062A\\u0645\\u0644\\u0643\\u0647\\u0627 \\u0648\\u062A\\u062D\\u0642\\u0642\\u062A \\u0645\\u0646\\u0647\\u0627.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0643\\u0641\\u064A \\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u0645\\u0639\\u0638\\u0645 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A. Deep \\u064A\\u0633\\u062A\\u062E\\u062F\\u0645 \\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0645\\u062A\\u0642\\u062F\\u0645\\u0629 \\u0648\\u0623\\u0628\\u0637\\u0623.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0642\\u0627\\u0639\\u062F\\u0629 \\u0627\\u0644\\u0628\\u064A\\u0627\\u0646\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u0634\\u0631\\u062D \\u0644\\u0643 \\u062E\\u0637\\u0648\\u0631\\u0629 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0629 \\u0648\\u0643\\u064A\\u0641\\u064A\\u0629 \\u0625\\u0635\\u0644\\u0627\\u062D\\u0647\\u0627.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0648\\u0633\\u064A\\u0628\\u062F\\u0623 SQLMap \\u0628\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0631\\u0627\\u0628\\u0637 \\u062A\\u0644\\u0642\\u0627\\u0626\\u064A\\u0627\\u064B \\u2014 \\u0627\\u062A\\u0631\\u0643 \\u0627\\u0644\\u0628\\u0627\\u0642\\u064A \\u0644\\u0647!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0634\\u0627\\u0647\\u062F SQLMap \\u0648\\u0647\\u0648 \\u064A\\u062E\\u062A\\u0628\\u0631 \\u0643\\u0644 Payload \\u0648\\u064A\\u0643\\u062A\\u0634\\u0641 \\u0646\\u0648\\u0639 \\u0642\\u0627\\u0639\\u062F\\u0629 \\u0627\\u0644\\u0628\\u064A\\u0627\\u0646\\u0627\\u062A \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629.\"}]", "مرحباً بك في SQLMap! الأداة التلقائية لاكتشاف واستغلال ثغرات SQL Injection." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0644\\u0631\\u0627\\u0628\\u0637 \\u0645\\u0639 \\u0643\\u0644\\u0645\\u0629 FUZZ \\u2014 \\u0645\\u062B\\u0627\\u0644: http://target.com/FUZZ \\u2014 ffuf \\u0633\\u064A\\u0633\\u062A\\u0628\\u062F\\u0644 FUZZ \\u0628\\u0643\\u0644 \\u0643\\u0644\\u0645\\u0629 \\u0645\\u0646 \\u0627\\u0644\\u0642\\u0627\\u0626\\u0645\\u0629.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Safe Mode \\u0644\\u0644\\u0645\\u062E\\u062A\\u0628\\u0631\\u0627\\u062A\\u060C Verified \\u0644\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u062D\\u0642\\u064A\\u0642\\u064A\\u0629 \\u0627\\u0644\\u062A\\u064A \\u062A\\u062D\\u0642\\u0642\\u062A \\u0645\\u0646 \\u0645\\u0644\\u0643\\u064A\\u062A\\u0647\\u0627.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0633\\u062A\\u062E\\u062F\\u0645 \\u0642\\u0627\\u0626\\u0645\\u0629 \\u0643\\u0644\\u0645\\u0627\\u062A \\u0623\\u0633\\u0627\\u0633\\u064A\\u0629. \\u064A\\u0645\\u0643\\u0646\\u0643 \\u062A\\u063A\\u064A\\u064A\\u0631 \\u0627\\u0644\\u0625\\u0639\\u062F\\u0627\\u062F\\u0627\\u062A \\u062D\\u0633\\u0628 \\u0627\\u0644\\u062D\\u0627\\u062C\\u0629.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0627\\u0644\\u0645\\u0633\\u0627\\u0631\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u062E\\u0628\\u0631\\u0643 \\u0623\\u064A\\u0647\\u0627 \\u0627\\u0644\\u0623\\u0647\\u0645 \\u0648\\u0623\\u064A\\u0647\\u0627 \\u0642\\u062F \\u064A\\u062D\\u062A\\u0648\\u064A \\u062B\\u063A\\u0631\\u0627\\u062A.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u2014 ffuf \\u0633\\u064A\\u0628\\u062F\\u0623 \\u0628\\u0633\\u0631\\u0639\\u0629 \\u0639\\u0627\\u0644\\u064A\\u0629! \\u0627\\u0644\\u0642\\u0627\\u0626\\u0645\\u0629 \\u0645\\u062D\\u0645\\u0644\\u0629 \\u0645\\u0633\\u0628\\u0642\\u0627\\u064B.\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0627\\u0644\\u0646\\u062A\\u0627\\u0626\\u062C \\u0633\\u062A\\u0638\\u0647\\u0631 \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629 \\u2014 \\u0643\\u0644 \\u0645\\u0633\\u0627\\u0631 \\u0645\\u0643\\u062A\\u0634\\u0641 \\u0645\\u0639 \\u062D\\u062C\\u0645 \\u0627\\u0644\\u0627\\u0633\\u062A\\u062C\\u0627\\u0628\\u0629 \\u0648\\u0643\\u0648\\u062F HTTP.\"}]", "أهلاً بك في ffuf! أسرع أداة لاكتشاف الملفات والمجلدات المخفية." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0631\\u0627\\u0628\\u0637 \\u0627\\u0644\\u0635\\u0641\\u062D\\u0629 \\u0627\\u0644\\u062A\\u064A \\u062A\\u0642\\u0628\\u0644 \\u0645\\u062F\\u062E\\u0644\\u0627\\u062A \\u2014 \\u0645\\u062B\\u0627\\u0644: http://target.com/search?q=test\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"\\u0627\\u062E\\u062A\\u0631 \\u0627\\u0644\\u0648\\u0636\\u0639 \\u0627\\u0644\\u0645\\u0646\\u0627\\u0633\\u0628 \\u062D\\u0633\\u0628 \\u0627\\u0644\\u0647\\u062F\\u0641: \\u062A\\u062F\\u0631\\u064A\\u0628 \\u0623\\u0648 \\u0645\\u0648\\u0642\\u0639 \\u062D\\u0642\\u064A\\u0642\\u064A.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u063A\\u0637\\u064A \\u0623\\u0646\\u0648\\u0627\\u0639 XSS \\u0627\\u0644\\u0631\\u0626\\u064A\\u0633\\u064A\\u0629 \\u2014 Reflected \\u0648 Stored.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u0634\\u0631\\u062D \\u0646\\u0648\\u0639 XSS \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641 \\u0648\\u0643\\u064A\\u0641\\u064A\\u0629 \\u0627\\u0633\\u062A\\u063A\\u0644\\u0627\\u0644\\u0647 \\u0648\\u062D\\u0645\\u0627\\u064A\\u062A\\u0647.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0648\\u0633\\u064A\\u062E\\u062A\\u0628\\u0631 Dalfox \\u0643\\u0644 \\u0646\\u0642\\u0627\\u0637 \\u0627\\u0644\\u0625\\u062F\\u062E\\u0627\\u0644 \\u062A\\u0644\\u0642\\u0627\\u0626\\u064A\\u0627\\u064B!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0634\\u0627\\u0647\\u062F \\u0627\\u0644\\u0640 Payloads \\u0627\\u0644\\u062A\\u064A \\u0646\\u062C\\u062D\\u062A \\u0648\\u0627\\u0644\\u062A\\u064A \\u0641\\u0634\\u0644\\u062A \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629 \\u0647\\u0646\\u0627.\"}]", "مرحباً بك في Dalfox! أداة متقدمة لاكتشاف ثغرات XSS." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0631\\u0627\\u0628\\u0637 \\u0627\\u0644\\u0645\\u0648\\u0642\\u0639 \\u0644\\u0645\\u0639\\u0631\\u0641\\u0629 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0627\\u0644\\u0645\\u0633\\u062A\\u062E\\u062F\\u0645\\u0629 \\u2014 CMS, Framework, Server, etc.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"WhatWeb \\u0623\\u062F\\u0627\\u0629 \\u0627\\u0633\\u062A\\u0637\\u0644\\u0627\\u0639 \\u0633\\u0644\\u0628\\u064A\\u0629 \\u2014 \\u0622\\u0645\\u0646\\u0629 \\u0644\\u0644\\u0627\\u0633\\u062A\\u062E\\u062F\\u0627\\u0645 \\u0641\\u064A \\u0645\\u0639\\u0638\\u0645 \\u0627\\u0644\\u062D\\u0627\\u0644\\u0627\\u062A.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0643\\u0641\\u064A \\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u0645\\u0639\\u0638\\u0645 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0628\\u0633\\u0631\\u0639\\u0629.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u062E\\u0628\\u0631\\u0643 \\u0628\\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0627\\u0644\\u0645\\u0639\\u0631\\u0648\\u0641\\u0629 \\u0644\\u0643\\u0644 \\u0625\\u0635\\u062F\\u0627\\u0631.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0628\\u062F\\u0621 \\u0627\\u0644\\u0641\\u062D\\u0635 \\u2014 \\u0627\\u0644\\u0646\\u062A\\u0627\\u0626\\u062C \\u0633\\u0631\\u064A\\u0639\\u0629 \\u062C\\u062F\\u0627\\u064B!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0634\\u0627\\u0647\\u062F \\u0643\\u0644 \\u0627\\u0644\\u062A\\u0642\\u0646\\u064A\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0645\\u0639 \\u062A\\u0641\\u0627\\u0635\\u064A\\u0644 \\u0627\\u0644\\u0625\\u0635\\u062F\\u0627\\u0631\\u0627\\u062A.\"}]", "أهلاً بك في WhatWeb! أداة لاكتشاف التقنيات المستخدمة في أي موقع." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0633\\u0645 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642 \\u2014 \\u0645\\u062B\\u0627\\u0644: example.com \\u2014 \\u0644\\u0641\\u062D\\u0635 \\u0633\\u062C\\u0644\\u0627\\u062A DNS \\u0627\\u0644\\u062E\\u0627\\u0635\\u0629 \\u0628\\u0647.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"dig \\u0623\\u062F\\u0627\\u0629 \\u0627\\u0633\\u062A\\u0639\\u0644\\u0627\\u0645 DNS \\u0639\\u0627\\u0645\\u0629 \\u2014 \\u0622\\u0645\\u0646\\u0629 \\u062A\\u0645\\u0627\\u0645\\u0627\\u064B \\u0644\\u0644\\u0627\\u0633\\u062A\\u062E\\u062F\\u0627\\u0645.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0639\\u0631\\u0636 \\u0633\\u062C\\u0644\\u0627\\u062A A. \\u064A\\u0645\\u0643\\u0646\\u0643 \\u062A\\u063A\\u064A\\u064A\\u0631 \\u0627\\u0644\\u0625\\u0639\\u062F\\u0627\\u062F\\u0627\\u062A \\u0644\\u0639\\u0631\\u0636 MX, NS, TXT \\u0648\\u063A\\u064A\\u0631\\u0647\\u0627.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0633\\u062C\\u0644\\u0627\\u062A DNS \\u0648\\u064A\\u0643\\u0634\\u0641 \\u0623\\u064A \\u0625\\u0639\\u062F\\u0627\\u062F\\u0627\\u062A \\u063A\\u064A\\u0631 \\u0622\\u0645\\u0646\\u0629.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0644\\u062D\\u0635\\u0648\\u0644 \\u0639\\u0644\\u0649 \\u0646\\u062A\\u0627\\u0626\\u062C DNS \\u0641\\u0648\\u0631\\u064A\\u0629!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0633\\u062A\\u0638\\u0647\\u0631 \\u0633\\u062C\\u0644\\u0627\\u062A DNS \\u0643\\u0627\\u0645\\u0644\\u0629 \\u0645\\u0639 TTL \\u0648\\u0623\\u0646\\u0648\\u0627\\u0639 \\u0627\\u0644\\u0633\\u062C\\u0644\\u0627\\u062A.\"}]", "مرحباً بك في dig! أداة لفحص سجلات DNS." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642 \\u0627\\u0644\\u0631\\u0626\\u064A\\u0633\\u064A \\u2014 \\u0645\\u062B\\u0627\\u0644: example.com \\u2014 \\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641 \\u062C\\u0645\\u064A\\u0639 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u0641\\u0631\\u0639\\u064A\\u0629.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Subfinder \\u064A\\u0639\\u0645\\u0644 \\u0628\\u0634\\u0643\\u0644 \\u0633\\u0644\\u0628\\u064A \\u2014 \\u0644\\u0627 \\u064A\\u062A\\u0635\\u0644 \\u0628\\u0627\\u0644\\u0647\\u062F\\u0641 \\u0645\\u0628\\u0627\\u0634\\u0631\\u0629.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0633\\u062A\\u062E\\u062F\\u0645 \\u062C\\u0645\\u064A\\u0639 \\u0627\\u0644\\u0645\\u0635\\u0627\\u062F\\u0631 \\u0627\\u0644\\u0645\\u062A\\u0627\\u062D\\u0629.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u062D\\u0644\\u0644 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u0645\\u0643\\u062A\\u0634\\u0641\\u0629 \\u0648\\u064A\\u062D\\u062F\\u062F \\u0627\\u0644\\u0623\\u0647\\u062F\\u0627\\u0641 \\u0627\\u0644\\u0623\\u0643\\u062B\\u0631 \\u0623\\u0647\\u0645\\u064A\\u0629.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0628\\u062F\\u0621 \\u0627\\u0644\\u0627\\u0643\\u062A\\u0634\\u0627\\u0641!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u0642\\u0627\\u0626\\u0645\\u0629 \\u0627\\u0644\\u0646\\u0637\\u0627\\u0642\\u0627\\u062A \\u0627\\u0644\\u0641\\u0631\\u0639\\u064A\\u0629 \\u0633\\u062A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u0648\\u0627\\u062D\\u062F\\u0629 \\u062A\\u0644\\u0648 \\u0627\\u0644\\u0623\\u062E\\u0631\\u0649.\"}]", "أهلاً بك في Subfinder! أداة لاكتشاف النطاقات الفرعية بشكل سلبي." });

            migrationBuilder.UpdateData(
                table: "OnboardingMessages",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "StepsJson", "WelcomeText" },
                values: new object[] { "[{\"Order\":1,\"TargetSelector\":\"#onboarding-target\",\"Title\":\"\\uD83C\\uDFAF \\u0627\\u0644\\u0647\\u062F\\u0641\",\"Message\":\"\\u0636\\u0639 \\u0627\\u0633\\u0645 \\u0635\\u0648\\u0631\\u0629 Docker \\u2014 \\u0645\\u062B\\u0627\\u0644: nginx:latest \\u2014 \\u0644\\u0641\\u062D\\u0635 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0641\\u064A\\u0647\\u0627.\"},{\"Order\":2,\"TargetSelector\":\"#onboarding-mode\",\"Title\":\"\\uD83D\\uDEE1\\uFE0F \\u0648\\u0636\\u0639 \\u0627\\u0644\\u0623\\u0645\\u0627\\u0646\",\"Message\":\"Trivy \\u064A\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0635\\u0648\\u0631 \\u0645\\u062D\\u0644\\u064A\\u0627\\u064B \\u2014 \\u0622\\u0645\\u0646 \\u062A\\u0645\\u0627\\u0645\\u0627\\u064B.\"},{\"Order\":3,\"TargetSelector\":\"#onboarding-profile\",\"Title\":\"\\uD83D\\uDCCB \\u0645\\u0644\\u0641 \\u0627\\u0644\\u0645\\u0633\\u062D\",\"Message\":\"Default \\u064A\\u0641\\u062D\\u0635 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0627\\u0644\\u0645\\u0639\\u0631\\u0648\\u0641\\u0629 CVEs \\u0641\\u064A \\u062C\\u0645\\u064A\\u0639 \\u0627\\u0644\\u062D\\u0632\\u0645.\"},{\"Order\":4,\"TargetSelector\":\"#onboarding-ai\",\"Title\":\"\\uD83E\\uDD16 \\u062A\\u062D\\u0644\\u064A\\u0644 AI\",\"Message\":\"AI \\u0633\\u064A\\u0644\\u062E\\u0635 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0627\\u0644\\u062D\\u0631\\u062C\\u0629 \\u0648\\u064A\\u0642\\u062A\\u0631\\u062D \\u0628\\u062F\\u0627\\u0626\\u0644 \\u0622\\u0645\\u0646\\u0629 \\u0644\\u0644\\u0635\\u0648\\u0631.\"},{\"Order\":5,\"TargetSelector\":\"#onboarding-launch\",\"Title\":\"\\uD83D\\uDE80 \\u0627\\u0644\\u062A\\u0634\\u063A\\u064A\\u0644\",\"Message\":\"\\u0627\\u0636\\u063A\\u0637 Launch \\u0644\\u0641\\u062D\\u0635 \\u0627\\u0644\\u0635\\u0648\\u0631\\u0629!\"},{\"Order\":6,\"TargetSelector\":\"#onboarding-console\",\"Title\":\"\\uD83D\\uDCBB \\u0648\\u062D\\u062F\\u0629 \\u0627\\u0644\\u062A\\u062D\\u0643\\u0645\",\"Message\":\"\\u062C\\u062F\\u0648\\u0644 \\u0627\\u0644\\u062B\\u063A\\u0631\\u0627\\u062A \\u0633\\u064A\\u0638\\u0647\\u0631 \\u0647\\u0646\\u0627 \\u0645\\u0639 \\u0645\\u0633\\u062A\\u0648\\u0649 \\u0627\\u0644\\u062E\\u0637\\u0648\\u0631\\u0629 \\u0644\\u0643\\u0644 \\u0648\\u0627\\u062D\\u062F\\u0629.\"}]", "مرحباً بك في Trivy! أداة لفحص صور Docker عن ثغرات أمنية." });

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
    }
}

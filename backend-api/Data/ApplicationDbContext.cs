using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data.Models;
using System.Text.Json;

namespace PentestHub.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<UserFollow> UserFollows { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Tool> Tools { get; set; }
    public DbSet<ToolInstallation> ToolInstallations { get; set; }
    public DbSet<ScanHistory> ScanHistory { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<Lab> Labs { get; set; }
    public DbSet<LabResult> LabResults { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<AIConversation> AIConversations { get; set; }
    public DbSet<KnowledgeBase> KnowledgeBases { get; set; }
    public DbSet<DomainVerification> DomainVerifications { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<UserBadge> UserBadges { get; set; }
    public DbSet<LabInstance> LabInstances { get; set; }
    public DbSet<ActiveLabInstance> ActiveLabInstances { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<SystemSettings> SystemSettings { get; set; }

    // Monetization & Usage Control
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<UserSubscription> UserSubscriptions { get; set; }
    public DbSet<AIUsageLog> AIUsageLogs { get; set; }
    public DbSet<AIUsageSummary> AIUsageSummaries { get; set; }
    public DbSet<GlobalTargetWhitelist> GlobalTargetWhitelist { get; set; }
    public DbSet<PolicyConsent> PolicyConsents { get; set; }
    public DbSet<AIRateLimit> AIRateLimits { get; set; }
    public DbSet<AbuseFlag> AbuseFlags { get; set; }
    public DbSet<OnboardingMessage> OnboardingMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).IsRequired();

            entity.Property(e => e.GithubUrl).HasMaxLength(255);
            entity.Property(e => e.TwitterUrl).HasMaxLength(255);
            entity.Property(e => e.LinkedinUrl).HasMaxLength(255);
            entity.Property(e => e.WebsiteUrl).HasMaxLength(255);

            entity.HasOne(e => e.Role)
                  .WithMany()
                  .HasForeignKey(e => e.RoleId);
        });

        // UserFollow configuration
        modelBuilder.Entity<UserFollow>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Follower)
                  .WithMany(u => u.Following)
                  .HasForeignKey(e => e.FollowerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Followed)
                  .WithMany(u => u.Followers)
                  .HasForeignKey(e => e.FollowedId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.FollowerId, e.FollowedId }).IsUnique();
        });

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId);
            entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // Tool configuration
        modelBuilder.Entity<Tool>(entity =>
        {
            entity.HasKey(e => e.ToolId);
            entity.Property(e => e.ToolName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.BinaryName).HasMaxLength(200);
            entity.Property(e => e.RequiredExtensions).HasMaxLength(100);
            entity.Property(e => e.DownloadUrl).HasMaxLength(500);
            entity.Property(e => e.PackageData).HasColumnType("LONGBLOB"); // For MySQL to allow large files
            entity.Property(e => e.PackageExtension).HasMaxLength(10);
        });

        // ToolInstallation configuration
        modelBuilder.Entity<ToolInstallation>(entity =>
        {
            entity.HasKey(e => e.InstallationId);
            entity.Property(e => e.InstallationPath).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Tool)
                  .WithMany()
                  .HasForeignKey(e => e.ToolId);
            // Ensure one installation per user per tool
            entity.HasIndex(e => new { e.UserId, e.ToolId }).IsUnique();
        });

        // ScanHistory configuration
        modelBuilder.Entity<ScanHistory>(entity =>
        {
            entity.HasKey(e => e.ScanId);
            entity.Property(e => e.Target).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Arguments).HasMaxLength(1000);
            entity.Property(e => e.RawOutput).HasColumnType("LONGTEXT");
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Tool)
                  .WithMany()
                  .HasForeignKey(e => e.ToolId);
        });

        // Report configuration
        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId);
            entity.Property(e => e.PdfPath).HasMaxLength(500);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.ScanHistory)
                  .WithMany()
                  .HasForeignKey(e => e.ScanId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Lab configuration
        modelBuilder.Entity<Lab>(entity =>
        {
            entity.HasKey(e => e.LabId);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Difficulty).HasMaxLength(20);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.LabType).HasMaxLength(50);
            entity.Property(e => e.Flag).HasMaxLength(500);
            entity.Property(e => e.DownloadPath).HasMaxLength(500);
            entity.Property(e => e.ChallengeType).HasMaxLength(50);
        });

        // LabResult configuration
        modelBuilder.Entity<LabResult>(entity =>
        {
            entity.HasKey(e => e.ResultId);
            entity.Property(e => e.Details).HasColumnType("LONGTEXT");
            entity.Property(e => e.AIFeedback).HasColumnType("LONGTEXT");
            entity.HasOne(e => e.Lab)
                  .WithMany()
                  .HasForeignKey(e => e.LabId);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
        });

        // Notification configuration
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Message).HasMaxLength(1000);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
        });

        // AIConversation configuration
        modelBuilder.Entity<AIConversation>(entity =>
        {
            entity.HasKey(e => e.MsgId);
            entity.Property(e => e.MessageText).IsRequired().HasColumnType("TEXT");
            entity.Property(e => e.ResponseText).HasColumnType("TEXT");
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
        });

        // KnowledgeBase configuration
        modelBuilder.Entity<KnowledgeBase>(entity =>
        {
            entity.HasKey(e => e.KnowledgeBaseId);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Content).IsRequired().HasColumnType("TEXT");
            entity.Property(e => e.Tags).HasMaxLength(500);
        });

        // DomainVerification configuration
        modelBuilder.Entity<DomainVerification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DomainName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.ProofPath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
        });

        // Badge configuration
        modelBuilder.Entity<Badge>(entity =>
        {
            entity.HasKey(e => e.BadgeId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IconUrl).HasMaxLength(500);
        });

        // UserBadge configuration
        modelBuilder.Entity<UserBadge>(entity =>
        {
            entity.HasKey(e => e.UserBadgeId);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Badge)
                  .WithMany()
                  .HasForeignKey(e => e.BadgeId);
        });

        // LabInstance configuration
        modelBuilder.Entity<LabInstance>(entity =>
        {
            entity.HasKey(e => e.InstanceId);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Lab)
                  .WithMany()
                  .HasForeignKey(e => e.LabId);
            entity.Property(e => e.ContainerId).HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
        });

        // ActiveLabInstance configuration
        modelBuilder.Entity<ActiveLabInstance>(entity =>
        {
            entity.ToTable("ActiveLabInstances");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
            entity.Property(e => e.ContainerId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DockerNetworkName).HasMaxLength(100);
            entity.Property(e => e.ContainerAlias).HasMaxLength(100);
            entity.Property(e => e.Domain).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => new { e.UserId, e.IsActive });
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(e => e.AuditId);
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId);
            entity.Property(e => e.Target).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Mode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => new { e.UserId, e.Timestamp });
            entity.HasIndex(e => e.Timestamp);
        });

        // SystemSettings configuration
        modelBuilder.Entity<SystemSettings>(entity =>
        {
            entity.ToTable("SystemSettings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Value).HasMaxLength(500);
            entity.HasIndex(e => e.Key).IsUnique();
        });

        // SubscriptionPlan configuration
        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PriceMonthly).HasColumnType("DECIMAL(10,2)");
            entity.Property(e => e.FeaturesJson).HasColumnType("TEXT");
        });

        // UserSubscription configuration
        modelBuilder.Entity<UserSubscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId);
            entity.Property(e => e.PaymentStatus).HasMaxLength(50);
            entity.Property(e => e.ExternalSubscriptionId).HasMaxLength(255);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Plan).WithMany().HasForeignKey(e => e.PlanId);
            entity.HasIndex(e => new { e.UserId, e.IsActive }); // Fast plan lookup
        });

        // AIUsageLog configuration
        modelBuilder.Entity<AIUsageLog>(entity =>
        {
            entity.HasKey(e => e.LogId);
            entity.Property(e => e.EstimatedCostUsd).HasColumnType("DECIMAL(12,8)");
            entity.Property(e => e.BlockReason).HasMaxLength(100);
            entity.Property(e => e.ErrorMessage).HasMaxLength(500);
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.RequestedAt }); // Fast per-user time queries
            entity.HasIndex(e => e.RequestedAt); // For system-wide time-range queries
        });

        // AIUsageSummary configuration
        modelBuilder.Entity<AIUsageSummary>(entity =>
        {
            entity.HasKey(e => e.SummaryId);
            entity.Property(e => e.TotalCostUsd).HasColumnType("DECIMAL(12,6)");
            entity.Property(e => e.PeriodType).HasConversion<int>();
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.PeriodType, e.Date }).IsUnique(); // Unique per user/period/date
        });

        // AIRateLimit configuration
        modelBuilder.Entity<AIRateLimit>(entity =>
        {
            entity.HasKey(e => e.RateLimitId);
            entity.Property(e => e.WindowType).HasConversion<int>();
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.WindowType }).IsUnique(); // One row per user per window type
        });

        // AbuseFlag configuration
        modelBuilder.Entity<AbuseFlag>(entity =>
        {
            entity.HasKey(e => e.FlagId);
            entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Severity).HasConversion<int>();
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.TriggerMetadata).HasColumnType("TEXT");
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.IsResolved }); // Fast unresolved flag check
        });

        // GlobalTargetWhitelist configuration
        modelBuilder.Entity<GlobalTargetWhitelist>(entity =>
        {
            entity.ToTable("GlobalTargetWhitelist");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Domain).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.HasIndex(e => e.Domain).IsUnique();
            entity.HasOne(e => e.AddedByUser).WithMany().HasForeignKey(e => e.AddedByUserId).OnDelete(DeleteBehavior.SetNull);
        });

        // OnboardingMessage configuration
        modelBuilder.Entity<OnboardingMessage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ToolName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.WelcomeText).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.MediaUrl).HasMaxLength(500);
            entity.Property(e => e.StepsJson).IsRequired().HasColumnType("TEXT");
        });

        // Seed initial data

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Admin" },
            new Role { RoleId = 2, RoleName = "Learner" },
            new Role { RoleId = 3, RoleName = "Professional" }
        );

        // Seed Subscription Plans
        modelBuilder.Entity<SubscriptionPlan>().HasData(
            new SubscriptionPlan
            {
                PlanId = 1,
                Name = "Free",
                DailyRequestLimit = 30,
                MonthlyRequestLimit = 900,
                RequestsPerMinute = 2,
                RequestsPerHour = 50,
                MonthlyTokenBudget = 150_000,
                PriceMonthly = 0m,
                Description = "Get started with AI-powered security analysis.",
                FeaturesJson = "[\"30 AI requests/day\",\"900 requests/month\",\"150K token budget\",\"Basic chat & scan analysis\"]",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new SubscriptionPlan
            {
                PlanId = 2,
                Name = "Pro HackSphere",
                DailyRequestLimit = 100,
                MonthlyRequestLimit = 3_000,
                RequestsPerMinute = 15,
                RequestsPerHour = 300,
                MonthlyTokenBudget = 5_000_000,
                PriceMonthly = 29m,
                Description = "Full access for security professionals.",
                FeaturesJson = "[\"100 AI requests/day\",\"3,000 requests/month\",\"5M token budget\",\"Priority processing\",\"Full history\",\"PDF AI reports\"]",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new SubscriptionPlan
            {
                PlanId = 3,
                Name = "Super HackSphere",
                DailyRequestLimit = 500,
                MonthlyRequestLimit = 15_000,
                RequestsPerMinute = 100,
                RequestsPerHour = 5_000,
                MonthlyTokenBudget = -1,
                PriceMonthly = 199m,
                Description = "Unlimited AI for teams and organizations.",
                FeaturesJson = "[\"500 daily requests\",\"15,000 monthly requests\",\"Unlimited token budget\",\"100 req/min rate limit\",\"Dedicated support\",\"Custom integrations\"]",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seed Badges
        modelBuilder.Entity<Badge>().HasData(
            new Badge { BadgeId = 1, Name = "Bronze Badge", Description = "Earned 100 points", PointsRequired = 100, IconUrl = "/badges/bronze.png" },
            new Badge { BadgeId = 2, Name = "Silver Badge", Description = "Earned 500 points", PointsRequired = 500, IconUrl = "/badges/silver.png" },
            new Badge { BadgeId = 3, Name = "Gold Badge", Description = "Earned 1000 points", PointsRequired = 1000, IconUrl = "/badges/gold.png" }
        );

        // Seed Admin User (username: admin, password: admin)
        // Note: Password hash is generated at runtime, not in seed data
        // Admin will be created via migration or initial setup

        modelBuilder.Entity<Tool>().HasData(GetInitialTools());

        // Seed SystemSettings defaults
        modelBuilder.Entity<SystemSettings>().HasData(
            new SystemSettings { Id = 1, Key = PentestHub.API.Data.Models.SystemSettings.Keys.DisableAllScans, Value = "false" },
            new SystemSettings { Id = 2, Key = PentestHub.API.Data.Models.SystemSettings.Keys.MaxConcurrentScansPerUser, Value = "3" },
            new SystemSettings { Id = 3, Key = PentestHub.API.Data.Models.SystemSettings.Keys.MaxScansPerHourPerUser, Value = "20" },
            new SystemSettings { Id = 4, Key = PentestHub.API.Data.Models.SystemSettings.Keys.ScanTimeoutMinutes, Value = "5" },
            new SystemSettings { Id = 5, Key = PentestHub.API.Data.Models.SystemSettings.Keys.MaxOutputSizeBytes, Value = "5242880" },
            new SystemSettings { Id = 6, Key = PentestHub.API.Data.Models.SystemSettings.Keys.TrustedRegistryPrefix, Value = "pentesthub/" }
        );

        // Seed GlobalTargetWhitelist (replaces hardcoded HashSet in ScopeValidationService)
        modelBuilder.Entity<GlobalTargetWhitelist>().HasData(
            new GlobalTargetWhitelist { Id = 1, Domain = "scanme.nmap.org", Reason = "Official Nmap test target", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new GlobalTargetWhitelist { Id = 2, Domain = "testphp.vulnweb.com", Reason = "Acunetix test vulnerable site", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new GlobalTargetWhitelist { Id = 3, Domain = "juice-shop.herokuapp.com", Reason = "OWASP Juice Shop", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new GlobalTargetWhitelist { Id = 4, Domain = "demo.testfire.net", Reason = "IBM test vulnerable site", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new GlobalTargetWhitelist { Id = 5, Domain = "hackthebox.com", Reason = "Hack The Box platform", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new GlobalTargetWhitelist { Id = 6, Domain = "tryhackme.com", Reason = "TryHackMe platform", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Seed Labs
        var labs = new List<Lab>
        {
            new Lab
            {
                LabId = 1,
                Title = "drop table",
                Slug = "drop-table",
                Description = "Practice identifying and exploiting SQL injection vulnerabilities in a vulnerable web application. Learn to use tools like SQLMap and manual techniques.\n\nStart the lab and navigate to the login page. Try to bypass authentication or use UNION injection to extract the flag.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Beginner",
                Category = "Web Security",
                LabType = "Web Application",
                Points = 10,
                Flag = "HackSphere{sql_1nj3ct10n_m4st3r}",
                DockerImage = "hacksphere-drop-table",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 2,
                Title = "net crawl",
                Slug = "net-crawl",
                Description = "Perform a complete network penetration test on a simulated corporate network. Practice reconnaissance, scanning, exploitation, and post-exploitation.\n\nEnumerate services, find credentials via FTP, and escalate privileges.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Intermediate",
                Category = "Network Security",
                LabType = "Network",
                Points = 25,
                Flag = "HackSphere{n3tw0rk_p3nt3st_pr0}",
                DockerImage = "hacksphere-net-crawl",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 3,
                Title = "cookie jar",
                Slug = "cookie-jar",
                Description = "Learn to identify and exploit various types of XSS vulnerabilities including reflected, stored, and DOM-based XSS attacks.\n\nExploit the guestbook and manipulate cookies to access the admin panel.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Beginner",
                Category = "Web Security",
                LabType = "Web Application",
                Points = 10,
                Flag = "HackSphere{xss_cr0ss_s1t3_scr1pt}",
                DockerImage = "hacksphere-cookie-jar",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 4,
                Title = "dig deeper",
                Slug = "dig-deeper",
                Description = "Conduct an open-source intelligence gathering exercise. Explore the corporate website, check robots.txt, HTML comments, and hidden pages to find the encoded flag.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Beginner",
                Category = "Reconnaissance",
                LabType = "OSINT",
                Points = 10,
                Flag = "HackSphere{0s1nt_1nv3st1g4t0r}",
                DockerImage = "hacksphere-dig-deeper",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 5,
                Title = "golden ticket",
                Slug = "golden-ticket",
                Description = "Practice Active Directory attack techniques including Kerberoasting, AS-REP Roasting, and privilege escalation.\n\nEnumerate domain users, find service accounts with SPNs, crack the Kerberos hash, and escalate to Domain Admin.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Advanced",
                Category = "Post-Exploitation",
                LabType = "Windows",
                Points = 50,
                Flag = "HackSphere{4ct1v3_d1r3ct0ry_pwn3d}",
                DockerImage = "hacksphere-golden-ticket",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 6,
                Title = "stack smash",
                Slug = "stack-smash",
                Description = "Learn buffer overflow exploitation techniques. Analyze the vulnerable C source code, find the correct padding size and return address to redirect execution.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Advanced",
                Category = "Exploitation",
                LabType = "Binary Exploitation",
                Points = 50,
                Flag = "HackSphere{buff3r_0v3rfl0w_r0p}",
                DockerImage = "hacksphere-stack-smash",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 7,
                Title = "air crack",
                Slug = "air-crack",
                Description = "Practice WiFi security assessment including WPA2 handshake capture and password cracking in a simulated wireless environment.\n\nCapture the handshake, crack the WPA2 password, and connect to the network.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Intermediate",
                Category = "Wireless",
                LabType = "Wireless",
                Points = 25,
                Flag = "HackSphere{w1r3l3ss_cr4ck3d}",
                DockerImage = "hacksphere-air-crack",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 8,
                Title = "broken key",
                Slug = "broken-key",
                Description = "Learn to test REST APIs for common vulnerabilities including IDOR, authentication bypass, and authorization flaws.\n\nExplore the API docs, exploit IDOR to leak admin credentials, and access the admin flag endpoint.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Intermediate",
                Category = "Web Security",
                LabType = "API",
                Points = 25,
                Flag = "HackSphere{4p1_s3cur1ty_bYp4ss}",
                DockerImage = "hacksphere-broken-key",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 9,
                Title = "enigma",
                Slug = "enigma",
                Description = "Solve cryptographic challenges including Caesar cipher decryption, Base64/Hex decoding, and XOR cipher analysis.\n\nComplete all 3 levels and combine the key parts to unlock the flag.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Intermediate",
                Category = "Cryptography",
                LabType = "Cryptography",
                Points = 25,
                Flag = "HackSphere{crypt0_ch4ll3ng3_s0lv3d}",
                DockerImage = "hacksphere-enigma",
                ContainerPort = 80,
                ChallengeType = "container"
            },
            new Lab
            {
                LabId = 10,
                Title = "crack me",
                Slug = "crack-me",
                Description = "Practice reverse engineering techniques. Analyze disassembly and decompiled code from a password-checking binary to recover the secret password.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Advanced",
                Category = "Reverse Engineering",
                LabType = "Reverse Engineering",
                Points = 50,
                Flag = "HackSphere{r3v3rs3_3ng1n33r1ng}",
                DockerImage = "hacksphere-crack-me",
                ContainerPort = 80,
                ChallengeType = "container"
            }
            ,
            new Lab
            {
                LabId = 11,
                Title = "calc",
                Slug = "calc",
                Description = "Download the challenge binary and reverse engineer it to find the hidden flag.\n\nThis is a classic reverse engineering challenge — analyze the executable, understand its logic, and extract the flag.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Intermediate",
                Category = "Reverse Engineering",
                LabType = "Reverse",
                Points = 30,
                Flag = "HackSphere{Ha@ck_The_3ky_reverse}",
                DownloadPath = "challenge-containerized/Reverse/calc.7z",
                ChallengeType = "download"
            },
            new Lab
            {
                LabId = 12,
                Title = "cash me",
                Slug = "cash-me",
                Description = "Start the challenge machine and navigate to the provided IP address in your browser. Explore the web application, find the vulnerability, and capture the flag.\n\nThis is a web exploitation challenge — look for common web vulnerabilities and exploit them to extract the flag.\n\nFlag format: HackSphere{.....}",
                Difficulty = "Intermediate",
                Category = "Web Security",
                LabType = "Web",
                Points = 30,
                Flag = "HackSphere{Ha@ck_The_3ky_web}",
                DockerImage = "hacksphere-cashme",
                ContainerPort = 80,
                ChallengeType = "container"
            }
        };

        modelBuilder.Entity<Lab>().HasData(labs);

        // Seed Onboarding Messages for tools
        SeedOnboardingMessages(modelBuilder);
    }

    private void SeedOnboardingMessages(ModelBuilder modelBuilder)
    {
        var messages = new List<OnboardingMessage>
        {
            new OnboardingMessage
            {
                Id = 1,
                ToolName = "Nmap",
                WelcomeText = "Welcome to Nmap! The most powerful tool for network discovery and security auditing.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the target address here — for example: scanme.nmap.org or any IP you want to scan." },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "Use Safe Mode for training on CTF labs, or Verified Mode to scan real domains you own." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default for a quick start, Deep for an advanced scan with service and version detection." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "After the scan, an intelligent analysis of your results from Gemini AI will appear here with security recommendations." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Ready? Click Launch Operation to start the scan! You can stop it at any time." },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "The results will stream here directly in real-time — just like using a real Terminal!" }
                })
            },
            new OnboardingMessage
            {
                Id = 2,
                ToolName = "SQLMap",
                WelcomeText = "Welcome to SQLMap! The automatic tool for detecting and exploiting SQL Injection vulnerabilities.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the vulnerable page URL here — example: http://testphp.vulnweb.com/listproducts.php?cat=1" },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "Use Safe Mode for training, or Verified to test sites you own and have verified." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default is enough to discover most vulnerabilities. Deep uses advanced techniques and is slower." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "AI will analyze the discovered database and explain the severity of the vulnerability and how to fix it." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Click Launch and SQLMap will start scanning the URL automatically — leave the rest to it!" },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "You will see SQLMap testing each Payload and discovering the database type directly." }
                })
            },
            new OnboardingMessage
            {
                Id = 3,
                ToolName = "ffuf",
                WelcomeText = "Welcome to ffuf! The fastest tool for discovering hidden files and directories.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the URL with the word FUZZ — example: http://target.com/FUZZ — ffuf will replace FUZZ with each word from the list." },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "Safe Mode for labs, Verified for real domains you have verified ownership of." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default uses a basic wordlist. You can change the settings as needed." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "AI will analyze the discovered paths and tell you which are the most important and which might contain vulnerabilities." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Click Launch — ffuf will start at high speed! The wordlist is pre-loaded." },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "The results will appear directly — each discovered path with its response size and HTTP code." }
                })
            },
            new OnboardingMessage
            {
                Id = 4,
                ToolName = "Dalfox",
                WelcomeText = "Welcome to Dalfox! An advanced tool for discovering XSS vulnerabilities.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the URL of the page that accepts inputs — example: http://target.com/search?q=test" },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "Choose the appropriate mode based on the target: training or a real site." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default covers the main XSS types — Reflected and Stored." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "AI will explain the type of XSS discovered, how to exploit it, and how to protect against it." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Click Launch and Dalfox will test all entry points automatically!" },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "You will see the successful and failed Payloads directly here." }
                })
            },
            new OnboardingMessage
            {
                Id = 5,
                ToolName = "WhatWeb",
                WelcomeText = "Welcome to WhatWeb! A tool for discovering the technologies used on any website.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the website URL to find out the technologies used — CMS, Framework, Server, etc." },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "WhatWeb is a passive reconnaissance tool — safe to use in most cases." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default is enough to discover most technologies quickly." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "AI will analyze the discovered technologies and tell you about known vulnerabilities for each version." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Click Launch to start the scan — results are very fast!" },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "You will see all discovered technologies with version details." }
                })
            },
            new OnboardingMessage
            {
                Id = 6,
                ToolName = "dig",
                WelcomeText = "Welcome to dig! A tool for querying DNS records.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the domain name — example: example.com — to check its DNS records." },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "dig is a public DNS query tool — completely safe to use." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default shows A records. You can change the settings to view MX, NS, TXT, and others." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "AI will analyze the DNS records and detect any insecure configurations." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Click Launch to get instant DNS results!" },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "The full DNS records will appear with TTL and record types." }
                })
            },
            new OnboardingMessage
            {
                Id = 7,
                ToolName = "Subfinder",
                WelcomeText = "Welcome to Subfinder! A tool for passively discovering subdomains.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the main domain — example: example.com — to discover all subdomains." },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "Subfinder works passively — it does not connect to the target directly." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default uses all available sources." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "AI will analyze the discovered subdomains and identify the most important targets." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Click Launch to start the discovery!" },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "The list of subdomains will appear here one by one." }
                })
            },
            new OnboardingMessage
            {
                Id = 8,
                ToolName = "Trivy",
                WelcomeText = "Welcome to Trivy! A tool for scanning Docker images for security vulnerabilities.",
                StepsJson = JsonSerializer.Serialize(new[]
                {
                    new OnboardingStep { Order = 1, TargetSelector = "#onboarding-target", Title = "🎯 Target", Message = "Enter the Docker image name — example: nginx:latest — to scan it for vulnerabilities." },
                    new OnboardingStep { Order = 2, TargetSelector = "#onboarding-mode", Title = "🛡️ Security Mode", Message = "Trivy scans images locally — completely safe to use." },
                    new OnboardingStep { Order = 3, TargetSelector = "#onboarding-profile", Title = "📋 Scan Profile", Message = "Default scans for known CVE vulnerabilities in all packages." },
                    new OnboardingStep { Order = 4, TargetSelector = "#onboarding-ai", Title = "🤖 AI Analysis", Message = "AI will summarize critical vulnerabilities and suggest safe alternative images." },
                    new OnboardingStep { Order = 5, TargetSelector = "#onboarding-launch", Title = "🚀 Launch", Message = "Click Launch to scan the image!" },
                    new OnboardingStep { Order = 6, TargetSelector = "#onboarding-console", Title = "💻 Console", Message = "The vulnerability table will appear here with the severity level for each one." }
                })
            }
        };

        modelBuilder.Entity<OnboardingMessage>().HasData(messages);
    }

    public static List<Tool> GetInitialTools()
    {
        return new List<Tool>
        {
            // WEB SECURITY
            new Tool { ToolId = 1, ToolName = "Nmap", Slug = "nmap", Description = "Network mapper and port scanner", Category = "Network", DockerImage = "pentesthub/nmap-tool:latest", RequiresDomainVerification = true, AllowedTargets = "scanme.nmap.org" },
            new Tool { ToolId = 2, ToolName = "SQLMap", Slug = "sqlmap", Description = "SQL injection detection tool", Category = "Web Security", DockerImage = "pentesthub/sqlmap-tool:latest", RequiresDomainVerification = true, AllowedTargets = "testphp.vulnweb.com" },
            new Tool { ToolId = 3, ToolName = "ffuf", Slug = "ffuf", Description = "Fast web fuzzer for content discovery", Category = "Web Security", DockerImage = "pentesthub/ffuf-tool:latest", RequiresDomainVerification = true },
            new Tool { ToolId = 5, ToolName = "Dalfox", Slug = "dalfox", Description = "XSS vulnerability scanner", Category = "Web Security", DockerImage = "pentesthub/dalfox-tool:latest", RequiresDomainVerification = true },
            new Tool { ToolId = 6, ToolName = "WhatWeb", Slug = "whatweb", Description = "Web technology fingerprinting", Category = "Web Security", DockerImage = "pentesthub/whatweb-tool:latest", RequiresDomainVerification = true },

            // NETWORK
            new Tool { ToolId = 7, ToolName = "dig", Slug = "dig", Description = "DNS lookup utility", Category = "Network", DockerImage = "pentesthub/dig-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 8, ToolName = "dnsrecon", Slug = "dnsrecon", Description = "DNS reconnaissance tool", Category = "Network", DockerImage = "pentesthub/dnsrecon-tool:latest", RequiresDomainVerification = true },
            new Tool { ToolId = 9, ToolName = "TestSSL", Slug = "testssl", Description = "SSL/TLS configuration tester", Category = "Network", DockerImage = "pentesthub/testssl-tool:latest", RequiresDomainVerification = true },

            // RECON
            new Tool { ToolId = 10, ToolName = "Subfinder", Slug = "subfinder", Description = "Passive subdomain discovery", Category = "Reconnaissance", DockerImage = "pentesthub/subfinder-tool:latest", RequiresDomainVerification = true },
            new Tool { ToolId = 11, ToolName = "Amass", Slug = "amass", Description = "Attack surface mapping (passive)", Category = "Reconnaissance", DockerImage = "pentesthub/amass-tool:latest", RequiresDomainVerification = true },
            new Tool { ToolId = 12, ToolName = "TheHarvester", Slug = "theharvester", Description = "Email and subdomain harvester", Category = "Reconnaissance", DockerImage = "pentesthub/theharvester-tool:latest", RequiresDomainVerification = true },

            // AUTH & CRYPTO
            new Tool { ToolId = 13, ToolName = "John", Slug = "john", Description = "Password hash analyzer (offline)", Category = "Auth & Crypto", DockerImage = "pentesthub/john-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 14, ToolName = "jwt-analyzer", Slug = "jwt-analyzer", Description = "JWT token security analyzer", Category = "Auth & Crypto", DockerImage = "pentesthub/jwt-analyzer-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 15, ToolName = "crypto-toolkit", Slug = "crypto-toolkit", Description = "Cryptographic analysis toolkit", Category = "Auth & Crypto", DockerImage = "pentesthub/crypto-toolkit:latest", RequiresDomainVerification = false },

            // FILE ANALYSIS
            new Tool { ToolId = 16, ToolName = "strings", Slug = "strings", Description = "Extract printable strings from files", Category = "File Analysis", DockerImage = "pentesthub/strings-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 17, ToolName = "exiftool", Slug = "exiftool", Description = "File metadata extractor", Category = "File Analysis", DockerImage = "pentesthub/exiftool-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 18, ToolName = "file-signature", Slug = "file-signature", Description = "File signature validator", Category = "File Analysis", DockerImage = "pentesthub/file-signature-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 19, ToolName = "entropy-analyzer", Slug = "entropy-analyzer", Description = "Entropy analysis for binary files", Category = "File Analysis", DockerImage = "pentesthub/entropy-analyzer-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 20, ToolName = "pe-analyzer", Slug = "pe-analyzer", Description = "PE file structure analyzer", Category = "File Analysis", DockerImage = "pentesthub/pe-analyzer-tool:latest", RequiresDomainVerification = false },

            // API SECURITY
            new Tool { ToolId = 21, ToolName = "openapi-parser", Slug = "openapi-parser", Description = "OpenAPI specification validator", Category = "API Security", DockerImage = "pentesthub/openapi-parser-tool:latest", RequiresDomainVerification = false },
            new Tool { ToolId = 22, ToolName = "graphql-checker", Slug = "graphql-checker", Description = "GraphQL introspection & security checker", Category = "API Security", DockerImage = "pentesthub/graphql-checker-tool:latest", RequiresDomainVerification = true },

            // DEVSECOPS
            new Tool { ToolId = 23, ToolName = "Trivy", Slug = "trivy", Description = "Container image vulnerability scanner", Category = "DevSecOps", DockerImage = "pentesthub/trivy-tool:latest", RequiresDomainVerification = false },
        };
    }
}

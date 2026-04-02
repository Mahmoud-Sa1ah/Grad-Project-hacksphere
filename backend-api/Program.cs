using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PentestHub.API.Data;
using PentestHub.API.Hubs;
using PentestHub.API.Data.Models;
using PentestHub.API.Services;
using PentestHub.API.Repositories;
using PentestHub.API.Middleware;
using PentestHub.API.Workers;
using System.Text;
using BCrypt.Net;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

// Load .env file
DotNetEnv.Env.Load();
builder.Configuration.AddEnvironmentVariables();

// Add services to the container
builder.Services.AddControllers();
builder.Services.Configure<FormOptions>(x =>
{
    x.ValueLengthLimit = int.MaxValue;
    x.MultipartBodyLengthLimit = 1073741824; // 1GB
    x.MemoryBufferThreshold = int.MaxValue;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PentestHub API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Database
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=PentestHub;User=root;Password=root;Port=3000;";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// JWT Authentication
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY") ?? builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey) || jwtKey.Length < 32)
{
    // In development, use a default key. In production, this MUST be set via environment/config.
    if (builder.Environment.IsDevelopment())
    {
        jwtKey = "DevOnlyFallbackKey_DoNotUseInProduction_AtLeast32Chars!!";
        Console.WriteLine("WARNING: Using development fallback JWT key. Set Jwt:Key in production!");
    }
    else
    {
        throw new InvalidOperationException(
            "FATAL: JWT signing key is not configured or is too short (min 32 chars). " +
            "Set 'Jwt:Key' in appsettings.json or environment variables.");
    }
}
var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? builder.Configuration["Jwt:Issuer"] ?? "PentestHub";
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? builder.Configuration["Jwt:Audience"] ?? "PentestHubUsers";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];

            // If the request is for our hub...
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) &&
                (path.StartsWithSegments("/hubs/launcher") || path.StartsWithSegments("/hubs/notifications")))
            {
                // Read the token out of the query string
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// SignalR
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000", "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IToolRepository, ToolRepository>();
builder.Services.AddScoped<ILabRepository, LabRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IToolService, ToolService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<ILabService, LabService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<ILauncherService, LauncherService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<IDomainService, DomainService>();
builder.Services.AddScoped<IScopeValidationService, ScopeValidationService>();

// Monetization & Control Services
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IUsageTrackingService, UsageTrackingService>();
builder.Services.AddScoped<IRateLimitService, RateLimitService>();
builder.Services.AddScoped<IMonitoringService, MonitoringService>();
builder.Services.AddScoped<IAbuseDetectionService, AbuseDetectionService>();

// AutoMapper (optional - can be added later if needed)
// builder.Services.AddAutoMapper(typeof(Program));

// Background Workers
builder.Services.AddHostedService<LabExpirationWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

// Serve static files from wwwroot (for uploaded images)
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// AI Monetization Middleware (runs before controllers, after auth)
app.UseMiddleware<AIRateLimitMiddleware>();
app.UseMiddleware<AIUsageLimitMiddleware>();

app.MapControllers();
app.MapHub<LauncherHub>("/hubs/launcher");
app.MapHub<NotificationHub>("/hubs/notifications");

// Ensure database is created and seed data
var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

// Always ensure database and all tables are created (this will create all tables from the model)
// Note: EnsureCreated() only creates if database doesn't exist, but won't add new tables to existing database
// For production, use migrations instead
try
{
    // First, ensure the database can connect
    if (!db.Database.CanConnect())
    {
        db.Database.EnsureCreated();
    }
    else
    {
        // Database exists, but we need to ensure all tables exist
        // Try to query a table to see if schema is up to date
        try
        {
            db.Database.ExecuteSqlRaw("SELECT 1 FROM Roles LIMIT 1");
        }
        catch
        {
            // Tables don't exist, recreate them
            Console.WriteLine("Database exists but tables are missing. Recreating database schema...");
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }
    }

    // Sync database schema manually (silent updates)
    Console.WriteLine("Syncing database schema...");
    var migrations = new[] {
        "ALTER TABLE Users ADD COLUMN TwoFactorSecret LONGTEXT NULL;",
        "ALTER TABLE Users ADD COLUMN IsTwoFactorEnabled BOOLEAN NOT NULL DEFAULT FALSE;",
        "ALTER TABLE Users ADD COLUMN ResetToken LONGTEXT NULL;",
        "ALTER TABLE Users ADD COLUMN ResetTokenExpires DATETIME(6) NULL;",
        "ALTER TABLE Users ADD COLUMN ProfilePhoto LONGTEXT NULL;",
        "ALTER TABLE Users ADD COLUMN Bio LONGTEXT NULL;",
        "ALTER TABLE Users MODIFY COLUMN ScanId int NULL;",
        "ALTER TABLE Tools ADD COLUMN PackageData LONGBLOB NULL;",
        "ALTER TABLE Users ADD COLUMN Points INT NOT NULL DEFAULT 0;",
        "ALTER TABLE Users ADD COLUMN CompletedRooms INT NOT NULL DEFAULT 0;",
        "ALTER TABLE Users ADD COLUMN Streak INT NOT NULL DEFAULT 0;",
        "ALTER TABLE Users ADD COLUMN LastLabSolvedDate DATETIME(6) NULL;",
        "ALTER TABLE Labs ADD COLUMN Points INT NOT NULL DEFAULT 0;",
        "ALTER TABLE Tools ADD COLUMN PackageExtension VARCHAR(10) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN VulnerabilityCount INT NOT NULL DEFAULT 0;",
        "ALTER TABLE Users ADD COLUMN Status INT NOT NULL DEFAULT 1;", // 1 = Verified as default
        "ALTER TABLE Tools ADD COLUMN RequiresDomainVerification BOOLEAN NOT NULL DEFAULT FALSE;",
        "ALTER TABLE Tools ADD COLUMN AllowedTargets LONGTEXT NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN Status INT NOT NULL DEFAULT 0;",
        "ALTER TABLE ScanHistory ADD COLUMN ContainerId VARCHAR(100) NULL;",
        "ALTER TABLE Tools ADD COLUMN DockerImage VARCHAR(100) NULL;",
        "ALTER TABLE Labs ADD COLUMN DockerImage VARCHAR(100) NULL;",
        "ALTER TABLE Labs ADD COLUMN ContainerPort INT NULL;",
        "CREATE TABLE IF NOT EXISTS LabInstances (InstanceId INT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, LabId INT NOT NULL, ContainerId VARCHAR(100), AssignedPort INT NOT NULL, Status VARCHAR(20) NOT NULL, StartedAt DATETIME(6) NOT NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE, FOREIGN KEY (LabId) REFERENCES Labs(LabId) ON DELETE CASCADE);",
        // Monetization tables
        "CREATE TABLE IF NOT EXISTS SubscriptionPlans (PlanId INT AUTO_INCREMENT PRIMARY KEY, Name VARCHAR(50) NOT NULL, DailyRequestLimit INT NOT NULL DEFAULT 10, MonthlyRequestLimit INT NOT NULL DEFAULT 100, RequestsPerMinute INT NOT NULL DEFAULT 2, RequestsPerHour INT NOT NULL DEFAULT 20, MonthlyTokenBudget BIGINT NOT NULL DEFAULT 50000, PriceMonthly DECIMAL(10,2) NOT NULL DEFAULT 0, Description VARCHAR(500), FeaturesJson TEXT, IsActive BOOLEAN NOT NULL DEFAULT TRUE, CreatedAt DATETIME(6) NOT NULL) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "CREATE TABLE IF NOT EXISTS UserSubscriptions (SubscriptionId INT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, PlanId INT NOT NULL DEFAULT 1, StartDate DATETIME(6) NOT NULL, EndDate DATETIME(6) NULL, IsActive BOOLEAN NOT NULL DEFAULT TRUE, BillingCycleStart DATETIME(6) NOT NULL, PaymentStatus VARCHAR(50) NOT NULL DEFAULT 'Free', ExternalSubscriptionId VARCHAR(255) NULL, CreatedAt DATETIME(6) NOT NULL, UpdatedAt DATETIME(6) NOT NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE, FOREIGN KEY (PlanId) REFERENCES SubscriptionPlans(PlanId)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "CREATE TABLE IF NOT EXISTS AIUsageLogs (LogId BIGINT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, RequestType INT NOT NULL DEFAULT 0, InputTokens INT NOT NULL DEFAULT 0, OutputTokens INT NOT NULL DEFAULT 0, TotalTokens INT NOT NULL DEFAULT 0, EstimatedCostUsd DECIMAL(12,8) NOT NULL DEFAULT 0, RequestedAt DATETIME(6) NOT NULL, DurationMs BIGINT NOT NULL DEFAULT 0, IsSuccess BOOLEAN NOT NULL DEFAULT TRUE, BlockReason VARCHAR(100) NULL, ErrorMessage VARCHAR(500) NULL, IpAddress VARCHAR(45) NULL, InputSizeBytes INT NOT NULL DEFAULT 0, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "CREATE TABLE IF NOT EXISTS AIUsageSummaries (SummaryId INT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, Date DATE NOT NULL, PeriodType INT NOT NULL DEFAULT 0, TotalRequests INT NOT NULL DEFAULT 0, TotalTokens BIGINT NOT NULL DEFAULT 0, TotalCostUsd DECIMAL(12,6) NOT NULL DEFAULT 0, SuccessfulRequests INT NOT NULL DEFAULT 0, BlockedRequests INT NOT NULL DEFAULT 0, LastUpdatedAt DATETIME(6) NOT NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "CREATE TABLE IF NOT EXISTS AIRateLimits (RateLimitId INT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, WindowType INT NOT NULL DEFAULT 0, WindowStart DATETIME(6) NOT NULL, RequestCount INT NOT NULL DEFAULT 0, LastRequestAt DATETIME(6) NOT NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "CREATE TABLE IF NOT EXISTS AbuseFlags (FlagId INT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, Reason VARCHAR(500) NOT NULL, Severity INT NOT NULL DEFAULT 0, FlaggedAt DATETIME(6) NOT NULL, IsResolved BOOLEAN NOT NULL DEFAULT FALSE, ResolvedAt DATETIME(6) NULL, ResolvedByAdminId INT NULL, Notes VARCHAR(1000) NULL, TriggerMetadata TEXT NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        // Performance indexes for monetization tables
        "CREATE INDEX IF NOT EXISTS idx_aiusagelog_user_time ON AIUsageLogs (UserId, RequestedAt);",
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_aiusagesummary_user_period_date ON AIUsageSummaries (UserId, PeriodType, Date);",
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_airatelimit_user_window ON AIRateLimits (UserId, WindowType);",
        // Security Architecture tables
        "CREATE TABLE IF NOT EXISTS ActiveLabInstances (Id INT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, LabId INT NOT NULL, ContainerId VARCHAR(100) NOT NULL, DockerNetworkName VARCHAR(100) NULL, ContainerAlias VARCHAR(100) NULL, Domain VARCHAR(255) NOT NULL, Port INT NOT NULL, ExternalPort INT NOT NULL DEFAULT 0, Expiration DATETIME(6) NOT NULL, IsActive BOOLEAN NOT NULL DEFAULT TRUE, CreatedAt DATETIME(6) NOT NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "ALTER TABLE ActiveLabInstances ADD COLUMN ExternalPort INT NOT NULL DEFAULT 0;",
        "ALTER TABLE ActiveLabInstances ADD COLUMN DockerNetworkName VARCHAR(100) NULL;",
        "ALTER TABLE ActiveLabInstances ADD COLUMN ContainerAlias VARCHAR(100) NULL;",
        "CREATE TABLE IF NOT EXISTS AuditLogs (AuditId BIGINT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, ToolId INT NOT NULL, Target VARCHAR(255) NOT NULL, Mode VARCHAR(50) NOT NULL, ResolvedIP VARCHAR(45) NULL, ContainerId VARCHAR(100) NULL, DockerImageDigest VARCHAR(255) NULL, ToolVersion VARCHAR(100) NULL, ArgumentsProfile VARCHAR(500) NULL, Status VARCHAR(50) NOT NULL, Details VARCHAR(1000) NULL, Timestamp DATETIME(6) NOT NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "CREATE TABLE IF NOT EXISTS SystemSettings (Id INT AUTO_INCREMENT PRIMARY KEY, `Key` VARCHAR(100) NOT NULL, Value VARCHAR(500) NOT NULL, UpdatedAt DATETIME(6) NOT NULL, UNIQUE INDEX idx_systemsettings_key (`Key`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "ALTER TABLE ScanHistory ADD COLUMN ToolVersion VARCHAR(100) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN DockerImageDigest VARCHAR(255) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN ArgumentsProfile VARCHAR(500) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN ScanMode VARCHAR(50) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN ResolvedIP VARCHAR(45) NULL;",
        "CREATE INDEX idx_auditlog_user_time ON AuditLogs (UserId, Timestamp);",
        "CREATE INDEX idx_activelab_user_active ON ActiveLabInstances (UserId, IsActive);",
        // Global Target Whitelist table
        "CREATE TABLE IF NOT EXISTS GlobalTargetWhitelist (Id INT AUTO_INCREMENT PRIMARY KEY, Domain VARCHAR(255) NOT NULL, AddedByUserId INT NULL, Reason VARCHAR(500) NULL, IsActive BOOLEAN NOT NULL DEFAULT TRUE, CreatedAt DATETIME(6) NOT NULL, UNIQUE INDEX idx_gtw_domain (Domain), FOREIGN KEY (AddedByUserId) REFERENCES Users(UserId) ON DELETE SET NULL) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",
        "ALTER TABLE Labs ADD COLUMN DurationMinutes INT NULL;",
        // Policy Consent table
        "CREATE TABLE IF NOT EXISTS PolicyConsents (Id INT AUTO_INCREMENT PRIMARY KEY, UserId INT NOT NULL, PolicyVersion VARCHAR(50) NOT NULL, AcceptedAt DATETIME(6) NOT NULL, IpAddress VARCHAR(50) NULL, UserAgent VARCHAR(500) NULL, FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"
    };

    foreach (var sql in migrations)
    {
        try { db.Database.ExecuteSqlRaw(sql); } catch { /* Ignore if exists or constraint fails */ }
    }

    // Phase 2: Secure Lab Runtime Sync (Ensuring these always exist)
    var secondaryMigrations = new[] {
        "ALTER TABLE ActiveLabInstances ADD COLUMN IF NOT EXISTS DockerNetworkName VARCHAR(100) NULL;",
        "ALTER TABLE Users ADD COLUMN IF NOT EXISTS IsFirstTimeUser TINYINT(1) DEFAULT 0;",
        "ALTER TABLE Labs ADD COLUMN IF NOT EXISTS DurationMinutes INT NULL;",
        "ALTER TABLE ActiveLabInstances ADD COLUMN IF NOT EXISTS ContainerAlias VARCHAR(100) NULL;",
        "ALTER TABLE Labs ADD COLUMN IF NOT EXISTS DockerImage VARCHAR(255) NULL;",
        "ALTER TABLE Labs ADD COLUMN IF NOT EXISTS ContainerPort INT NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN IF NOT EXISTS ToolVersion VARCHAR(100) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN IF NOT EXISTS DockerImageDigest VARCHAR(255) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN IF NOT EXISTS ArgumentsProfile VARCHAR(500) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN IF NOT EXISTS ScanMode VARCHAR(50) NULL;",
        "ALTER TABLE ScanHistory ADD COLUMN IF NOT EXISTS ResolvedIP VARCHAR(45) NULL;"
    };

    foreach (var sql in secondaryMigrations)
    {
        // Try standard ALTER first, then with IF NOT EXISTS if supported, but stay safe with try/catch
        try { db.Database.ExecuteSqlRaw(sql.Replace(" IF NOT EXISTS", "")); } catch { }
    }



    // Update Lab points if they are still 0 (silent update for existing data)
    try
    {
        db.Database.ExecuteSqlRaw("UPDATE Labs SET Points = 10 WHERE LabId IN (1, 3, 4);");
        db.Database.ExecuteSqlRaw("UPDATE Labs SET Points = 25 WHERE LabId IN (2, 7, 8, 9);");
        db.Database.ExecuteSqlRaw("UPDATE Labs SET Points = 50 WHERE LabId IN (5, 6, 10);");
    }
    catch { /* Silent */ }

    try
    {
        db.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS KnowledgeBases (
                KnowledgeBaseId INT AUTO_INCREMENT PRIMARY KEY,
                Title VARCHAR(200) NOT NULL,
                Category VARCHAR(100) NOT NULL,
                Content TEXT NOT NULL,
                Tags VARCHAR(500),
                IsPublished BOOLEAN NOT NULL DEFAULT TRUE,
                CreatedAt DATETIME(6) NOT NULL,
                UpdatedAt DATETIME(6) NULL,
                CreatedBy INT NULL
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
        ");

        db.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS Badges (
                BadgeId INT AUTO_INCREMENT PRIMARY KEY,
                Name VARCHAR(100) NOT NULL,
                Description VARCHAR(500),
                PointsRequired INT NOT NULL,
                IconUrl VARCHAR(500)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
        ");

        db.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS UserBadges (
                UserBadgeId INT AUTO_INCREMENT PRIMARY KEY,
                UserId INT NOT NULL,
                BadgeId INT NOT NULL,
                DateEarned DATETIME(6) NOT NULL,
                CONSTRAINT FK_UserBadges_Users_UserId FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
                CONSTRAINT FK_UserBadges_Badges_BadgeId FOREIGN KEY (BadgeId) REFERENCES Badges(BadgeId) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
        ");

        // Explicitly clear any accidentally seeded or old banned tools
        db.Database.ExecuteSqlRaw("DELETE FROM Tools;");
        db.Tools.AddRange(ApplicationDbContext.GetInitialTools());
        db.SaveChanges();

        // Seed Roles if empty
        if (!db.Roles.Any())
        {
            db.Roles.AddRange(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Learner" },
                new Role { RoleId = 3, RoleName = "Professional" }
            );
            db.SaveChanges();
        }

        // Seed Badges if empty
        if (!db.Badges.Any())
        {
            db.Badges.AddRange(
                new Badge { Name = "Bronze Badge", Description = "Earned 100 points", PointsRequired = 100, IconUrl = "/badges/bronze.png" },
                new Badge { Name = "Silver Badge", Description = "Earned 500 points", PointsRequired = 500, IconUrl = "/badges/silver.png" },
                new Badge { Name = "Gold Badge", Description = "Earned 1000 points", PointsRequired = 1000, IconUrl = "/badges/gold.png" }
            );
            db.SaveChanges();
        }

        // Seed Subscription Plans if empty
        if (!db.SubscriptionPlans.Any())
        {
            db.SubscriptionPlans.AddRange(
                new PentestHub.API.Data.Models.SubscriptionPlan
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
                    CreatedAt = DateTime.UtcNow
                },
                new PentestHub.API.Data.Models.SubscriptionPlan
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
                    FeaturesJson = "[\"100 AI requests/day\",\"2,000 requests/month\",\"2M token budget\",\"Priority processing\",\"PDF AI reports\"]",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new PentestHub.API.Data.Models.SubscriptionPlan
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
                    FeaturesJson = "[\"500 daily requests\",\"15,000 monthly requests\",\"Unlimited token budget\",\"100 req/min rate limit\",\"Dedicated support\"]",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
            db.SaveChanges();
            Console.WriteLine("Subscription plans seeded successfully.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Warning: Table creation or seeding failed: {ex.Message}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Warning: Database sync issue: {ex.Message}");
}

app.Run();


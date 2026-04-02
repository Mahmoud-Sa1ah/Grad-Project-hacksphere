using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PentestHub.API.Data;
using PentestHub.API.Data.Models;
using PentestHub.API.Repositories;

namespace PentestHub.API.Services;

public class LabService : ILabService
{
    private readonly ILabRepository _labRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAIService _aiService;
    private readonly ApplicationDbContext _context;
    private readonly int _defaultDurationMinutes;
    private readonly string _publicHostname;

    public LabService(ILabRepository labRepository, IUserRepository userRepository, IAIService aiService, ApplicationDbContext context, IConfiguration configuration)
    {
        _labRepository = labRepository;
        _userRepository = userRepository;
        _aiService = aiService;
        _context = context;

        // Read default lab duration from config (fallback: 60 minutes)
        _defaultDurationMinutes = configuration.GetValue<int>("Lab:DefaultDurationMinutes", 60);

        // Read the public-facing hostname for lab URLs
        // Uses the first entry from Server:PublicAddresses, falls back to "localhost" for local dev
        var publicAddresses = configuration["Server:PublicAddresses"];
        _publicHostname = "localhost";
        if (!string.IsNullOrWhiteSpace(publicAddresses))
        {
            var first = publicAddresses.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
            if (!string.IsNullOrEmpty(first))
                _publicHostname = first;
        }
    }

    public async Task<List<Lab>> GetAllLabsAsync()
    {
        var labs = await _labRepository.GetAllAsync();
        return labs.ToList();
    }

    public async Task<Lab?> GetLabByIdAsync(int labId)
    {
        return await _labRepository.GetByIdAsync(labId);
    }

    public async Task<LabResult> SubmitLabResultAsync(int userId, int labId, string details)
    {
        // Check if user has already solved this lab
        var existingResult = await _labRepository.GetUserLabResultAsync(userId, labId);

        if (existingResult != null)
        {
            return existingResult;
        }

        var lab = await _labRepository.GetByIdAsync(labId);

        // Flag validation: if the lab has a flag, check the submission matches
        if (lab != null && !string.IsNullOrEmpty(lab.Flag))
        {
            if (string.IsNullOrEmpty(details) || details.Trim() != lab.Flag)
            {
                throw new InvalidOperationException("Incorrect flag. Try again!");
            }
        }
        var result = new LabResult
        {
            LabId = labId,
            UserId = userId,
            Details = details,
            Score = 100,
            CompletionTime = DateTime.UtcNow
        };

        await _labRepository.AddLabResultAsync(result);

        // GAMIFICATION LOGIC
        var user = await _userRepository.GetByIdAsync(userId);
        if (user != null && lab != null)
        {
            user.Points += lab.Points;
            user.CompletedRooms++;

            var today = DateTime.UtcNow.Date;
            if (user.LastLabSolvedDate.HasValue)
            {
                var lastSolved = user.LastLabSolvedDate.Value.Date;
                if (lastSolved == today.AddDays(-1))
                {
                    user.Streak++;
                }
                else if (lastSolved < today.AddDays(-1))
                {
                    user.Streak = 1;
                }
            }
            else
            {
                user.Streak = 1;
            }
            user.LastLabSolvedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            // Award Badges
            var badges = await _labRepository.GetAllBadgesAsync();
            var userBadgeIds = await _labRepository.GetUserBadgeIdsAsync(userId);

            foreach (var badge in badges)
            {
                if (user.Points >= badge.PointsRequired && !userBadgeIds.Contains(badge.BadgeId))
                {
                    await _labRepository.AddUserBadgeAsync(new UserBadge
                    {
                        UserId = userId,
                        BadgeId = badge.BadgeId,
                        DateEarned = DateTime.UtcNow
                    });
                }
            }
        }

        await _labRepository.SaveChangesAsync();
        await _userRepository.SaveChangesAsync();

        return result;
    }

    public async Task<List<LabResult>> GetUserLabResultsAsync(int userId)
    {
        var results = await _labRepository.GetUserResultsAsync(userId);
        return results.ToList();
    }

    public async Task<List<object>> GetLabSolversAsync(int labId)
    {
        var results = await _labRepository.GetLabSolversAsync(labId);
        var solvers = results
            .Select(r => new
            {
                r.UserId,
                Name = r.User != null ? r.User.Name : "Unknown",
                ProfilePhoto = r.User != null ? r.User.ProfilePhoto : null,
                DateSolved = r.CompletionTime
            })
            .ToList();

        // Group in memory to ensure uniqueness per user and take the first solve
        var uniqueSolvers = solvers
            .GroupBy(s => s.UserId)
            .Select(g => (object)g.First())
            .ToList();

        return uniqueSolvers;
    }
    public async Task<LabInstance> StartLabSessionAsync(int userId, int labId)
    {
        var existing = await _labRepository.GetLabInstanceAsync(userId, labId);
        if (existing != null && existing.Status == "Running")
        {
            return existing;
        }

        var lab = await _labRepository.GetByIdAsync(labId);
        if (lab == null) throw new Exception("Lab not found");
        if (string.IsNullOrEmpty(lab.DockerImage)) throw new Exception("This lab does not have a container image.");

        // 1. Generate unique names
        var containerName = $"lab-{userId}-{labId}";
        var networkName = $"lab-net-{userId}-{labId}";

        // Cleanup old if exists
        try
        {
            System.Diagnostics.Process.Start(@"C:\Program Files\Docker\Docker\resources\bin\docker.exe", $"rm -f {containerName}").WaitForExit();
            System.Diagnostics.Process.Start(@"C:\Program Files\Docker\Docker\resources\bin\docker.exe", $"network rm {networkName}").WaitForExit();
        }
        catch { }

        // 2. Create dedicated isolated network
        var netProcess = new System.Diagnostics.ProcessStartInfo
        {
            FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
            Arguments = $"network create {networkName}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        System.Diagnostics.Process.Start(netProcess)?.WaitForExit();

        var hostPort = GetFreePort();
        var internalPort = lab.ContainerPort ?? 80;

        // 3. Start Container in isolated network with target alias AND host port mapping
        var securityFlags = $"--cap-drop=ALL --security-opt=no-new-privileges --memory=\"512m\" --cpus=\"1.0\" --network {networkName} --network-alias targetlab";
        var processInfo = new System.Diagnostics.ProcessStartInfo
        {
            FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
            Arguments = $"run -d --rm --name {containerName} -p {hostPort}:{internalPort} {securityFlags} {lab.DockerImage}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        var process = System.Diagnostics.Process.Start(processInfo);
        if (process == null) throw new Exception("Failed to start docker process");

        string output = await process.StandardOutput.ReadToEndAsync();
        string error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            Console.WriteLine($"Docker Error: {error}");
            throw new Exception($"Failed to start lab container: {error}");
        }

        var containerId = output.Trim();

        // 4. Update legacy tracking
        var instance = new LabInstance
        {
            UserId = userId,
            LabId = labId,
            ContainerId = containerName,
            AssignedPort = hostPort,
            Status = "Running",
            StartedAt = DateTime.UtcNow
        };
        await _labRepository.AddLabInstanceAsync(instance);
        await _labRepository.SaveChangesAsync();

        // Duration priority: per-lab override → global config → 60 min fallback
        var durationMinutes = lab.DurationMinutes ?? _defaultDurationMinutes;
        var expiration = DateTime.UtcNow.AddMinutes(durationMinutes);

        // 5. Update Secure ActiveLabInstance for CTF Whitelisting + Expiration
        var activeLab = new ActiveLabInstance
        {
            UserId = userId,
            LabId = labId,
            ContainerId = containerName,
            DockerNetworkName = networkName,
            ContainerAlias = "targetlab",
            Domain = "targetlab", // Internal DNS name inside the docker network
            Port = internalPort,
            ExternalPort = hostPort,
            Expiration = expiration,
            IsActive = true
        };
        _context.ActiveLabInstances.Add(activeLab);
        await _context.SaveChangesAsync();

        return instance;
    }

    public async Task<bool> StopLabSessionAsync(int userId, int labId)
    {
        var existing = await _labRepository.GetLabInstanceAsync(userId, labId);
        var activeLab = await _context.ActiveLabInstances.FirstOrDefaultAsync(l => l.UserId == userId && l.LabId == labId && l.IsActive);

        var containerName = $"lab-{userId}-{labId}";
        var networkName = $"lab-net-{userId}-{labId}";

        try
        {
            // Stop/Remove container (--rm handles removal usually, but rm -f forces it)
            var stopInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                Arguments = $"rm -f {containerName}",
                CreateNoWindow = true,
                UseShellExecute = false
            };
            System.Diagnostics.Process.Start(stopInfo)?.WaitForExit();

            // Remove network
            var netInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                Arguments = $"network rm {networkName}",
                CreateNoWindow = true,
                UseShellExecute = false
            };
            System.Diagnostics.Process.Start(netInfo)?.WaitForExit();
        }
        catch { }

        // Clear tracking
        if (existing != null)
        {
            existing.Status = "Stopped";
            await _labRepository.DeleteLabInstanceAsync(existing);
            await _labRepository.SaveChangesAsync();
        }

        if (activeLab != null)
        {
            activeLab.IsActive = false;
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<List<LabInstance>> GetActiveLabSessionsAsync(int userId)
    {
        return await _labRepository.GetActiveLabInstancesAsync(userId);
    }

    public async Task<object?> GetLabStatusAsync(int userId, int labId)
    {
        var activeLab = await _context.ActiveLabInstances
            .FirstOrDefaultAsync(l => l.UserId == userId && l.LabId == labId && l.IsActive);

        if (activeLab == null || activeLab.Expiration <= DateTime.UtcNow)
        {
            return new { IsRunning = false };
        }

        return new
        {
            isRunning = true,
            containerAlias = activeLab.ContainerAlias,
            // Force UTC kind so JSON serializer appends 'Z' → JavaScript parses as UTC correctly
            expiresAt = DateTime.SpecifyKind(activeLab.Expiration, DateTimeKind.Utc),
            domain = _publicHostname, // External-facing hostname from Server:PublicAddresses config
            port = activeLab.ExternalPort, // Return host port to user
            containerId = activeLab.ContainerId
        };
    }

    private int GetFreePort()
    {
        var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        int port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    public async Task<Lab?> GetLabBySlugAsync(string slug)
    {
        return await _labRepository.GetBySlugAsync(slug);
    }
}


using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data.Models;
using PentestHub.API.Repositories;

namespace PentestHub.API.Services;

public class LabService : ILabService
{
    private readonly ILabRepository _labRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAIService _aiService;

    public LabService(ILabRepository labRepository, IUserRepository userRepository, IAIService aiService)
    {
        _labRepository = labRepository;
        _userRepository = userRepository;
        _aiService = aiService;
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

        // Start Container
        // docker run -d -P --rm --name lab-{userId}-{labId} {image}
        var containerName = $"lab-{userId}-{labId}";
        
        // Cleanup old if exists
        try {
            System.Diagnostics.Process.Start(@"C:\Program Files\Docker\Docker\resources\bin\docker.exe", $"rm -f {containerName}").WaitForExit();
        } catch {}

        var securityFlags = "--cap-drop=ALL --security-opt=no-new-privileges --memory=\"512m\" --cpus=\"1.0\"";
        var processInfo = new System.Diagnostics.ProcessStartInfo
        {
            FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
            Arguments = $"run -d -P --rm --name {containerName} {securityFlags} {lab.DockerImage}",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        var process = System.Diagnostics.Process.Start(processInfo);
        if (process == null) throw new Exception("Failed to start docker process");
        await process.WaitForExitAsync();
        
        if (process.ExitCode != 0) throw new Exception("Failed to start lab container");

        var containerId = (await process.StandardOutput.ReadToEndAsync()).Trim();

        // Get mapped port
        // docker port {containerName} {internalPort}
        // Assuming internal port 80 or 8080 or the one defined in Lab.ContainerPort
        var internalPort = lab.ContainerPort ?? 80;
        
        var portProcess = new System.Diagnostics.ProcessStartInfo
        {
            FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
            Arguments = $"port {containerName} {internalPort}",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        
        var pProc = System.Diagnostics.Process.Start(portProcess);
        if (pProc == null) throw new Exception("Failed to get port mapping");
        await pProc.WaitForExitAsync();
        var portOutput = await pProc.StandardOutput.ReadToEndAsync();
        // Output format: 0.0.0.0:32768
        
        int assignedPort = 0;
        if (!string.IsNullOrEmpty(portOutput))
        {
            var parts = portOutput.Split(':');
            if (parts.Length > 1) 
            {
                int.TryParse(parts.Last().Trim(), out assignedPort);
            }
        }

        var instance = new LabInstance
        {
            UserId = userId,
            LabId = labId,
            ContainerId = containerName, // storing name as ID for easier management
            AssignedPort = assignedPort,
            Status = "Running",
            StartedAt = DateTime.UtcNow
        };

        await _labRepository.AddLabInstanceAsync(instance);
        await _labRepository.SaveChangesAsync();

        return instance;
    }

    public async Task<bool> StopLabSessionAsync(int userId, int labId)
    {
        var instance = await _labRepository.GetLabInstanceAsync(userId, labId);
        if (instance == null) return false;

        try
        {
            var stopInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                Arguments = $"rm -f {instance.ContainerId}",
                CreateNoWindow = true,
                UseShellExecute = false
            };
            System.Diagnostics.Process.Start(stopInfo)?.WaitForExit();
        }
        catch {}

        instance.Status = "Stopped";
        await _labRepository.DeleteLabInstanceAsync(instance); // Or keep history? Requirement implied isolation per session.
        await _labRepository.SaveChangesAsync();
        return true;
    }

    public async Task<List<LabInstance>> GetActiveLabSessionsAsync(int userId)
    {
        return await _labRepository.GetActiveLabInstancesAsync(userId);
    }
}


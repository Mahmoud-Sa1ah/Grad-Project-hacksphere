using System.Text.Json.Serialization;

namespace PentestHub.API.Data.Models;

public class Lab
{
    public int LabId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Difficulty { get; set; }
    public string? Category { get; set; }
    public string? LabType { get; set; }
    public int Points { get; set; }

    public string? DockerImage { get; set; }
    public int? ContainerPort { get; set; } // Internal port to expose

    // Challenge fields
    [JsonIgnore]
    public string? Flag { get; set; } // The correct flag for validation (never exposed to client)
    public string? DownloadPath { get; set; } // Relative path to downloadable challenge file
    public string? ChallengeType { get; set; } // "download", "container", or null (classic lab)

    /// <summary>
    /// Optional per-lab expiration override in minutes.
    /// If null, the global default from Lab:DefaultDurationMinutes config is used.
    /// </summary>
    public int? DurationMinutes { get; set; }
}


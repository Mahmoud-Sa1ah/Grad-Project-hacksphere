namespace PentestHub.API.Data.DTOs;

public class MiniProfileDTO
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? ProfilePhoto { get; set; }
    public string Role { get; set; } = string.Empty;
    public int Points { get; set; }
    public int CompletedRooms { get; set; }
    public int Streak { get; set; }
    public int Rank { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }
    public bool IsFollowing { get; set; }
    public string? GithubUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? LinkedinUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public List<BadgeDTO> Badges { get; set; } = new List<BadgeDTO>();
}

public class BadgeDTO
{
    public int BadgeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
}

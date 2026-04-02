namespace PentestHub.API.Data.Models;

public class KnowledgeBase
{
    public int KnowledgeBaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty; // Legacy
    public string Tags { get; set; } = string.Empty; // Comma-separated tags
    public bool IsPublished { get; set; } = true;

    // New Metadata Fields
    public string Difficulty { get; set; } = string.Empty;
    public int EstimatedReadTimeMinutes { get; set; }
    public bool IsFeatured { get; set; }

    // SEO Fields
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;

    // Media
    public string ThumbnailUrl { get; set; } = string.Empty;
    public bool HasManualThumbnail { get; set; }

    // Structured Block Content
    public string ContentBlocksJson { get; set; } = "[]";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public int? CreatedBy { get; set; } // Admin user ID who created it
}

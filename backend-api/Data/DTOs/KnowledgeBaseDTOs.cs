namespace PentestHub.API.DTOs;

public class KnowledgeBaseArticleDto
{
    public int KnowledgeBaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public int EstimatedReadTimeMinutes { get; set; }
    public bool IsFeatured { get; set; }
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public bool HasManualThumbnail { get; set; }
    public string ContentBlocksJson { get; set; } = string.Empty; // Stored JSON
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ArticleSubmissionDto
{
    public ArticleMetadataDto Metadata { get; set; } = new ArticleMetadataDto();
    public List<ContentBlockDto> Blocks { get; set; } = new List<ContentBlockDto>();
}

public class ArticleMetadataDto
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public int EstimatedReadTimeMinutes { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; }
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public bool HasManualThumbnail { get; set; }
}

public class ContentBlockDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public dynamic? Data { get; set; } // Can receive arbitrary JSON payload representing the block
}

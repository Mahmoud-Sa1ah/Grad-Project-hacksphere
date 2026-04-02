using PentestHub.API.Data.DTOs;

namespace PentestHub.API.Services;

public interface IAIService
{
    Task<AIResponseDto> AnalyzeScanOutputAsync(AIAnalyzeDto analyzeDto, int userId = 0);
    Task<string> GenerateLabFeedbackAsync(string details, string labTitle, string labDescription);
    Task<string> ChatAsync(ChatDto dto, int userId);
    IAsyncEnumerable<string> ChatStreamAsync(ChatDto dto, int userId, CancellationToken ct = default);
}


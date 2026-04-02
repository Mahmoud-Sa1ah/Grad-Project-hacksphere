namespace PentestHub.API.Data.Models;

public class OnboardingMessage
{
    public int Id { get; set; }
    public string ToolName { get; set; } = string.Empty;
    public string WelcomeText { get; set; } = string.Empty;
    public string? MediaUrl { get; set; }
    public string StepsJson { get; set; } = "[]"; // JSON array of OnboardingStep
}

public class OnboardingStep
{
    public int Order { get; set; }
    public string TargetSelector { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.Models;
using System.Security.Claims;
using System.Text.Json;

namespace PentestHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OnboardingController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public OnboardingController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("{toolName}")]
    public async Task<IActionResult> GetOnboardingMessage(string toolName)
    {
        var message = await _context.OnboardingMessages
            .FirstOrDefaultAsync(m => m.ToolName.ToLower() == toolName.ToLower());

        if (message == null)
        {
            return NotFound(new { message = "No onboarding data found for this tool." });
        }

        var steps = JsonSerializer.Deserialize<List<OnboardingStep>>(message.StepsJson) ?? new List<OnboardingStep>();

        return Ok(new
        {
            toolName = message.ToolName,
            welcomeText = message.WelcomeText,
            mediaUrl = message.MediaUrl,
            steps = steps.OrderBy(s => s.Order)
        });
    }

    [HttpPost("complete")]
    public async Task<IActionResult> CompleteOnboarding()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var user = await _context.Users.FindAsync(userId);

        if (user != null)
        {
            user.IsFirstTimeUser = false;
            await _context.SaveChangesAsync();
        }

        return Ok(new { message = "Onboarding completed." });
    }
}

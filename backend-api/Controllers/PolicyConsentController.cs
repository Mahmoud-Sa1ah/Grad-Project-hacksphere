using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.Models;
using System.Security.Claims;

namespace PentestHub.API.Controllers;

[ApiController]
[Route("api/policy-consent")]
public class PolicyConsentController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    // Current policy version, should match frontend
    private const string CurrentPolicyVersion = "v1.0";

    public PolicyConsentController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("status")]
    [Authorize]
    public async Task<IActionResult> GetConsentStatus()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
        {
            return Unauthorized();
        }

        var hasConsented = await _context.PolicyConsents
            .AnyAsync(p => p.UserId == userId && p.PolicyVersion == CurrentPolicyVersion);

        return Ok(new { hasConsented });
    }

    [HttpPost("accept")]
    [Authorize]
    public async Task<IActionResult> AcceptPolicy()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
        {
            return Unauthorized();
        }

        // Check if already consented to current version
        var existingConsent = await _context.PolicyConsents
            .FirstOrDefaultAsync(p => p.UserId == userId && p.PolicyVersion == CurrentPolicyVersion);

        if (existingConsent != null)
        {
            return Ok(new { message = "Policy already accepted." });
        }

        var consent = new PolicyConsent
        {
            UserId = userId,
            PolicyVersion = CurrentPolicyVersion,
            AcceptedAt = DateTime.UtcNow,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = Request.Headers["User-Agent"].ToString()
        };

        // Truncate UserAgent if too long
        if (consent.UserAgent?.Length > 500)
        {
            consent.UserAgent = consent.UserAgent.Substring(0, 500);
        }

        _context.PolicyConsents.Add(consent);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Policy accepted successfully." });
    }
}

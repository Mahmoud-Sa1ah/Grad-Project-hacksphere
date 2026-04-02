using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Services;
using System.Security.Claims;

namespace PentestHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ToolsController : ControllerBase
{
    private readonly IToolService _toolService;
    private readonly ILauncherService _launcherService;
    private readonly IConfiguration _configuration;
    private readonly IDomainService _domainService;

    public ToolsController(
        IToolService toolService,
        ILauncherService launcherService,
        IConfiguration configuration,
        IDomainService domainService)
    {
        _toolService = toolService;
        _launcherService = launcherService;
        _configuration = configuration;
        _domainService = domainService;
    }



    [HttpGet]
    public async Task<IActionResult> GetAllTools()
    {
        var tools = await _toolService.GetAllToolsAsync();
        return Ok(tools);
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetToolBySlug(string slug)
    {
        var tool = await _toolService.GetToolBySlugAsync(slug);
        if (tool == null) return NotFound();
        return Ok(tool);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTool(int id)
    {
        var tool = await _toolService.GetToolByIdAsync(id);
        if (tool == null) return NotFound();
        return Ok(tool);
    }



    [HttpPost("scan")]
    public async Task<IActionResult> CreateScan([FromBody] ScanRequestDto scanRequest)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        try
        {
            // ToolService now handles all verification and initial launch
            var scan = await _toolService.CreateScanAsync(userId, scanRequest);
            return Ok(scan);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("stop/{scanId}")]
    public async Task<IActionResult> StopScan(int scanId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        // Verify ownership
        var scan = await _toolService.GetScanByIdAsync(scanId, userId);
        if (scan == null)
        {
            return NotFound("Scan not found or access denied.");
        }

        await _launcherService.StopToolAsync(scanId);
        return Ok(new { message = "Stop signal sent." });
    }

    [HttpGet("scans")]
    public async Task<IActionResult> GetUserScans()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var scans = await _toolService.GetUserScansAsync(userId);
        return Ok(scans);
    }

    [HttpGet("scans/{id}")]
    public async Task<IActionResult> GetScan(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var scan = await _toolService.GetScanByIdAsync(id, userId);
        if (scan == null)
        {
            return NotFound();
        }
        return Ok(scan);
    }
    [HttpDelete("scans/{id}")]
    public async Task<IActionResult> DeleteScan(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var result = await _toolService.DeleteScanAsync(id, userId);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}


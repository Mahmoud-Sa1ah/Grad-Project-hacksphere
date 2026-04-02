using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PentestHub.API.Services;
using System.Security.Claims;

namespace PentestHub.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LabsController : ControllerBase
{
    private readonly ILabService _labService;

    public LabsController(ILabService labService)
    {
        _labService = labService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllLabs()
    {
        var labs = await _labService.GetAllLabsAsync();
        return Ok(labs);
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetLabBySlug(string slug)
    {
        var lab = await _labService.GetLabBySlugAsync(slug);
        if (lab == null) return NotFound();
        return Ok(lab);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLab(int id)
    {
        var lab = await _labService.GetLabByIdAsync(id);
        if (lab == null) return NotFound();
        return Ok(lab);
    }

    [HttpPost("{id}/submit")]
    public async Task<IActionResult> SubmitLabResult(int id, [FromBody] LabSubmissionDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        // Use flag if provided, otherwise fall back to details
        var submission = !string.IsNullOrEmpty(dto.Flag) ? dto.Flag : dto.Details;

        try
        {
            var result = await _labService.SubmitLabResultAsync(userId, id, submission);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> DownloadChallenge(int id)
    {
        var lab = await _labService.GetLabByIdAsync(id);
        if (lab == null) return NotFound();
        if (string.IsNullOrEmpty(lab.DownloadPath)) return BadRequest(new { message = "This challenge has no downloadable file." });

        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..");
        var filePath = Path.GetFullPath(Path.Combine(basePath, lab.DownloadPath));

        if (!System.IO.File.Exists(filePath))
            return NotFound(new { message = "Challenge file not found on server." });

        var fileName = Path.GetFileName(filePath);
        var contentType = "application/octet-stream";
        return PhysicalFile(filePath, contentType, fileName);
    }

    [HttpGet("results")]
    public async Task<IActionResult> GetUserResults()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var results = await _labService.GetUserLabResultsAsync(userId);
        return Ok(results);
    }

    [HttpGet("results/{userId}")]
    public async Task<IActionResult> GetUserResultsByUserId(int userId)
    {
        var results = await _labService.GetUserLabResultsAsync(userId);
        return Ok(results);
    }

    [HttpGet("{id}/solvers")]
    public async Task<IActionResult> GetLabSolvers(int id)
    {
        var solvers = await _labService.GetLabSolversAsync(id);
        return Ok(solvers);
    }

    [HttpPost("{id}/start")]
    public async Task<IActionResult> StartLab(int id)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var instance = await _labService.StartLabSessionAsync(userId, id);
            return Ok(instance);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/stop")]
    public async Task<IActionResult> StopLab(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var result = await _labService.StopLabSessionAsync(userId, id);
        if (!result) return NotFound(new { message = "Lab session not found" });
        return Ok(new { message = "Lab session stopped" });
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActiveSessions()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var sessions = await _labService.GetActiveLabSessionsAsync(userId);
        return Ok(sessions);
    }

    [HttpGet("{id}/status")]
    public async Task<IActionResult> GetLabStatus(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var status = await _labService.GetLabStatusAsync(userId, id);
        return Ok(status);
    }
}

public class LabSubmissionDto
{
    public string Details { get; set; } = string.Empty;
    public string? Flag { get; set; }
}


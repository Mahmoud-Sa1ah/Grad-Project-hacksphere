using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public interface ILabService
{
    Task<List<Lab>> GetAllLabsAsync();
    Task<Lab?> GetLabByIdAsync(int labId);
    Task<LabResult> SubmitLabResultAsync(int userId, int labId, string details);
    Task<List<LabResult>> GetUserLabResultsAsync(int userId);
    Task<List<object>> GetLabSolversAsync(int labId);
    Task<LabInstance> StartLabSessionAsync(int userId, int labId);
    Task<bool> StopLabSessionAsync(int userId, int labId);
    Task<List<LabInstance>> GetActiveLabSessionsAsync(int userId);
    Task<object?> GetLabStatusAsync(int userId, int labId);
    Task<Lab?> GetLabBySlugAsync(string slug);
}

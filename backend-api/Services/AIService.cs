using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace PentestHub.API.Services;

public class AIService : IAIService
{
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly IUsageTrackingService _usageTracking;
    private readonly IAbuseDetectionService _abuseDetection;
    private readonly ISubscriptionService _subscriptionService;

    public AIService(IConfiguration configuration, ApplicationDbContext context,
        IUsageTrackingService usageTracking, IAbuseDetectionService abuseDetection,
        ISubscriptionService subscriptionService)
    {
        _configuration = configuration;
        _context = context;
        _httpClient = new HttpClient();
        _usageTracking = usageTracking;
        _abuseDetection = abuseDetection;
        _subscriptionService = subscriptionService;
    }

    public async Task<AIResponseDto> AnalyzeScanOutputAsync(AIAnalyzeDto analyzeDto, int userId = 0)
    {
        var apiKey = _configuration["AI:ApiKey"];
        var apiUrl = $"{_configuration["AI:ApiUrl"]}?key={apiKey}";

        var scanContext = string.IsNullOrEmpty(analyzeDto.TargetType) ? "Standard" : analyzeDto.TargetType;

        var labContext = analyzeDto.TargetType == "Lab"
            ? @"
IMPORTANT CONTEXT: This scan targets a deliberately vulnerable LAB CONTAINER running in an isolated Docker network on the PentestHub CTF training platform. Internal IPs (172.x.x.x, 10.x.x.x) and Docker aliases (e.g. 'targetlab') are VALID live targets. Do NOT dismiss them as unreachable, non-routable, or 'service down'. Analyze ALL open ports, services, banners, and version strings as real exploitable vulnerabilities in this simulated environment."
            : "";

        var prompt = $@"Analyze the following penetration testing scan output and provide a comprehensive security assessment.

Tool: {analyzeDto.Tool}
Target: {analyzeDto.Target}
Scan Context: {scanContext}
{labContext}
Output:
{analyzeDto.RawOutput}

Please provide:
1. A concise summary of findings. If everything looks secure, explicitly mention that ""Everything looks good"".
2. Recommended next steps. If no actions are needed, state ""No immediate action required, your system appears secure"". If any dangerous, suspicious, or ""wired"" output is found, provide detailed remediation steps.
3. A risk score (0-100)
4. Potential attack paths
5. Remediation recommendations
6. Total number of vulnerabilities found (vulnerability_count)

Format your response EXACTLY as a JSON object with these keys: summary, next_steps, risk_score, attack_path, recommendations, vulnerability_count. 
Do not include any other text or markdown blocks, just the raw JSON.";

        var requestBody = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        // Limit Check & Abuse check
        if (userId > 0)
        {
            var plan = await _subscriptionService.GetUserPlanAsync(userId);
            var todayCount = await _usageTracking.GetTodayRequestCountAsync(userId);
            var monthCount = await _usageTracking.GetMonthRequestCountAsync(userId);

            var dailyOk = await _subscriptionService.CheckDailyLimitAsync(userId, plan, todayCount);
            var monthlyOk = await _subscriptionService.CheckMonthlyLimitAsync(userId, plan, monthCount);

            if (!dailyOk || !monthlyOk)
            {
                return new AIResponseDto
                {
                    Summary = "LIMIT_EXCEEDED",
                    NextSteps = "Upgrade your plan to unlock automated AI security insights.",
                    RiskScore = 0,
                    AttackPath = "",
                    Recommendations = "",
                    VulnerabilityCount = 0
                };
            }

            var abuseResult = await _abuseDetection.CheckForAbuseAsync(userId, prompt, AIRequestType.ScanAnalyze);
            if (abuseResult.ShouldBlock)
            {
                if (userId > 0)
                    await _usageTracking.LogRequestAsync(userId, AIRequestType.ScanAnalyze,
                        0, 0, 0, false, blockReason: "Abuse", inputSizeBytes: Encoding.UTF8.GetByteCount(prompt));
                return new AIResponseDto
                {
                    Summary = "Request blocked due to suspicious activity.",
                    NextSteps = "Contact support if you believe this is an error.",
                    RiskScore = 0,
                    AttackPath = "",
                    Recommendations = "",
                    VulnerabilityCount = 0
                };
            }
        }

        var stopwatch = Stopwatch.StartNew();
        var inputTokens = _usageTracking.EstimateTokens(prompt);

        try
        {
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            stopwatch.Stop();

            if (response.IsSuccessStatusCode)
            {
                var jsonDoc = JsonDocument.Parse(responseContent);
                var aiMessage = jsonDoc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                if (!string.IsNullOrEmpty(aiMessage))
                {
                    aiMessage = aiMessage.Replace("```json", "").Replace("```", "").Trim();

                    try
                    {
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var aiResponse = JsonSerializer.Deserialize<AIResponseDto>(aiMessage, options);
                        if (aiResponse != null)
                        {
                            var outputTokens = _usageTracking.EstimateTokens(aiMessage);
                            if (userId > 0)
                                await _usageTracking.LogRequestAsync(userId, AIRequestType.ScanAnalyze,
                                    inputTokens, outputTokens, stopwatch.ElapsedMilliseconds, true);
                            return aiResponse;
                        }
                    }
                    catch { /* Fallback if JSON parsing fails */ }
                }
            }

            if (userId > 0)
                await _usageTracking.LogRequestAsync(userId, AIRequestType.ScanAnalyze,
                    inputTokens, 0, stopwatch.ElapsedMilliseconds, false,
                    errorMessage: $"HTTP {response.StatusCode}");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            if (userId > 0)
                await _usageTracking.LogRequestAsync(userId, AIRequestType.ScanAnalyze,
                    inputTokens, 0, stopwatch.ElapsedMilliseconds, false, errorMessage: ex.Message);
        }

        return new AIResponseDto
        {
            Summary = "AI analysis service is currently unavailable. Please review the raw output manually.",
            NextSteps = "1. Review the scan output carefully\n2. Identify potential vulnerabilities\n3. Plan remediation steps",
            RiskScore = 50,
            AttackPath = "Review scan output to identify attack vectors",
            Recommendations = "Ensure all systems are patched and properly configured",
            VulnerabilityCount = 0
        };
    }

    public async Task<string> GenerateLabFeedbackAsync(string details, string labTitle, string labDescription, int userId = 0)
    {
        var apiKey = _configuration["AI:ApiKey"];
        var apiUrl = $"{_configuration["AI:ApiUrl"]}?key={apiKey}";

        var prompt = $@"Provide feedback on this lab submission:

Lab: {labTitle}
Description: {labDescription}
Submission Details: {details}

Provide constructive feedback on the submission, highlighting strengths and areas for improvement.";

        var requestBody = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        var stopwatch = Stopwatch.StartNew();
        var inputTokens = _usageTracking.EstimateTokens(prompt);

        try
        {
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            stopwatch.Stop();

            if (response.IsSuccessStatusCode)
            {
                var jsonDoc = JsonDocument.Parse(responseContent);
                var feedback = jsonDoc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                var outputTokens = _usageTracking.EstimateTokens(feedback);
                if (userId > 0)
                    await _usageTracking.LogRequestAsync(userId, AIRequestType.LabFeedback,
                        inputTokens, outputTokens, stopwatch.ElapsedMilliseconds, true);

                return feedback ?? "Feedback generation unavailable.";
            }

            if (userId > 0)
                await _usageTracking.LogRequestAsync(userId, AIRequestType.LabFeedback,
                    inputTokens, 0, stopwatch.ElapsedMilliseconds, false,
                    errorMessage: $"HTTP {response.StatusCode}");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            if (userId > 0)
                await _usageTracking.LogRequestAsync(userId, AIRequestType.LabFeedback,
                    inputTokens, 0, stopwatch.ElapsedMilliseconds, false, errorMessage: ex.Message);
        }

        return "AI feedback service is currently unavailable. Your submission has been recorded.";
    }

    public async Task<string> ChatAsync(ChatDto dto, int userId)
    {
        var apiKey = _configuration["AI:ApiKey"];
        var apiUrl = $"{_configuration["AI:ApiUrl"]}?key={apiKey}";

        // Abuse check on incoming message
        var abuseResult = await _abuseDetection.CheckForAbuseAsync(userId, dto.Message ?? "", AIRequestType.Chat);
        if (abuseResult.ShouldBlock)
        {
            await _usageTracking.LogRequestAsync(userId, AIRequestType.Chat,
                0, 0, 0, false, blockReason: "Abuse",
                inputSizeBytes: Encoding.UTF8.GetByteCount(dto.Message ?? ""));
            return "Your request was blocked due to suspicious activity. If you believe this is an error, please contact support.";
        }

        // Get conversation history
        var recentMessages = await _context.AIConversations
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(5)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        // AI System Rules and Instructions
        var systemPrompt = @"You are a cybersecurity AI assistant for CyberToolkit Security Testing Platform. Your role is to help users with:

1. **Security Testing Guidance:**
   - Explain how to use security tools effectively
   - Interpret scan results and identify vulnerabilities
   - Provide remediation recommendations
   - Suggest next steps in penetration testing workflows

2. **Tool Assistance:**
   - Help users understand tool parameters and arguments
   - Troubleshoot tool execution issues
   - Recommend appropriate tools for specific tasks

3. **Security Best Practices:**
   - Provide secure coding practices
   - Explain common vulnerabilities (OWASP Top 10, etc.)
   - Guide on responsible disclosure

4. **Rules:**
   - Always prioritize security and ethical hacking practices
   - Never provide instructions for illegal activities
   - Encourage responsible security testing
   - Focus on defensive security and remediation
   - Be concise but thorough in explanations

5. **Response Format:**
   - Use clear, structured responses
   - Provide actionable advice
   - Include relevant examples when helpful
   - Reference security standards when appropriate";

        var contents = new List<object>();

        contents.Add(new { role = "user", parts = new[] { new { text = "SYSTEM INSTRUCTIONS: " + systemPrompt } } });
        contents.Add(new { role = "model", parts = new[] { new { text = "I understand my role and rules. How can I assist you today?" } } });

        foreach (var msg in recentMessages)
        {
            contents.Add(new { role = "user", parts = new[] { new { text = msg.MessageText } } });
            if (!string.IsNullOrEmpty(msg.ResponseText))
            {
                contents.Add(new { role = "model", parts = new[] { new { text = msg.ResponseText } } });
            }
        }

        var messageParts = new List<object>();
        messageParts.Add(new { text = dto.Message });

        if (!string.IsNullOrEmpty(dto.FileData))
        {
            messageParts.Add(new
            {
                inline_data = new
                {
                    mime_type = dto.FileType ?? "application/octet-stream",
                    data = dto.FileData
                }
            });
        }

        contents.Add(new { role = "user", parts = messageParts.ToArray() });

        var requestBody = new { contents = contents };

        // Build full prompt string just for token estimation
        var fullPromptText = systemPrompt + " " + dto.Message;
        var stopwatch = Stopwatch.StartNew();
        var inputTokens = _usageTracking.EstimateTokens(fullPromptText);
        var inputBytes = Encoding.UTF8.GetByteCount(dto.Message ?? "");

        try
        {
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            stopwatch.Stop();

            string aiResponse = "I'm sorry, I'm having trouble processing your request right now.";

            if (response.IsSuccessStatusCode)
            {
                var jsonDoc = JsonDocument.Parse(responseContent);
                aiResponse = jsonDoc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? aiResponse;
            }
            else
            {
                Console.WriteLine($"[AI ERROR] Gemini API returned {response.StatusCode}: {responseContent}");
            }

            // Save conversation
            var conversation = new AIConversation
            {
                UserId = userId,
                MessageText = dto.Message ?? string.Empty,
                ResponseText = aiResponse,
                CreatedAt = DateTime.UtcNow
            };

            _context.AIConversations.Add(conversation);

            // Log usage
            var outputTokens = _usageTracking.EstimateTokens(aiResponse);
            await _usageTracking.LogRequestAsync(userId, AIRequestType.Chat,
                inputTokens, outputTokens, stopwatch.ElapsedMilliseconds,
                response.IsSuccessStatusCode,
                errorMessage: response.IsSuccessStatusCode ? null : $"HTTP {response.StatusCode}",
                inputSizeBytes: inputBytes);

            await _context.SaveChangesAsync();

            return aiResponse;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _usageTracking.LogRequestAsync(userId, AIRequestType.Chat,
                inputTokens, 0, stopwatch.ElapsedMilliseconds, false, errorMessage: ex.Message,
                inputSizeBytes: inputBytes);
            return "AI chat service is currently unavailable. Please try again later.";
        }
    }

    public async IAsyncEnumerable<string> ChatStreamAsync(
        ChatDto dto, int userId,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        var apiKey = _configuration["AI:ApiKey"];

        // Build stream URL by replacing generateContent with streamGenerateContent
        var baseUrl = _configuration["AI:ApiUrl"] ?? "";
        var streamUrl = baseUrl.Replace("generateContent", "streamGenerateContent")
                               + $"?alt=sse&key={apiKey}";

        // Abuse detection (same as ChatAsync)
        var abuseResult = await _abuseDetection.CheckForAbuseAsync(userId, dto.Message ?? "", AIRequestType.Chat);
        if (abuseResult.ShouldBlock)
        {
            await _usageTracking.LogRequestAsync(userId, AIRequestType.Chat, 0, 0, 0, false,
                blockReason: "Abuse", inputSizeBytes: Encoding.UTF8.GetByteCount(dto.Message ?? ""));
            yield return "Your request was blocked due to suspicious activity.";
            yield break;
        }

        // Conversation history (same as ChatAsync)
        var recentMessages = await _context.AIConversations
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(5)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(ct);

        var systemPrompt = @"You are a cybersecurity AI assistant for CyberToolkit Security Testing Platform. Your role is to help users with security testing guidance, tool assistance, and security best practices. Always prioritize ethical hacking. Be concise but thorough.";

        var contents = new List<object>
        {
            new { role = "user",  parts = new[] { new { text = "SYSTEM INSTRUCTIONS: " + systemPrompt } } },
            new { role = "model", parts = new[] { new { text = "Understood. How can I assist you today?" } } }
        };

        foreach (var msg in recentMessages)
        {
            contents.Add(new { role = "user", parts = new[] { new { text = msg.MessageText } } });
            if (!string.IsNullOrEmpty(msg.ResponseText))
                contents.Add(new { role = "model", parts = new[] { new { text = msg.ResponseText } } });
        }

        var messageParts = new List<object> { new { text = dto.Message } };
        if (!string.IsNullOrEmpty(dto.FileData))
            messageParts.Add(new { inline_data = new { mime_type = dto.FileType ?? "application/octet-stream", data = dto.FileData } });

        contents.Add(new { role = "user", parts = messageParts.ToArray() });

        var requestBody = new { contents };
        var json = JsonSerializer.Serialize(requestBody);
        var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

        var inputTokens = _usageTracking.EstimateTokens(systemPrompt + " " + dto.Message);
        var inputBytes = Encoding.UTF8.GetByteCount(dto.Message ?? "");
        var stopwatch = Stopwatch.StartNew();
        var fullResponse = new StringBuilder();

        HttpResponseMessage? httpResponse = null;
        try
        {
            // Key: ResponseHeadersRead allows streaming body without buffering
            var request = new HttpRequestMessage(HttpMethod.Post, streamUrl) { Content = httpContent };
            httpResponse = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errBody = await httpResponse.Content.ReadAsStringAsync(ct);
                Console.WriteLine($"[AI STREAM ERROR] {httpResponse.StatusCode}: {errBody}");
                yield return "Sorry, the AI service returned an error. Please try again.";
                yield break;
            }

            using var stream = await httpResponse.Content.ReadAsStreamAsync(ct);
            using var reader = new System.IO.StreamReader(stream);

            while (!reader.EndOfStream && !ct.IsCancellationRequested)
            {
                var line = await reader.ReadLineAsync();
                if (line == null) break;

                // SSE lines look like: "data: {...json...}"
                if (!line.StartsWith("data:")) continue;
                var dataStr = line["data:".Length..].Trim();
                if (dataStr == "[DONE]") break;
                if (string.IsNullOrEmpty(dataStr)) continue;

                string? chunk = null;
                try
                {
                    var doc = JsonDocument.Parse(dataStr);
                    chunk = doc.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();
                }
                catch { /* malformed chunk — skip */ }

                if (!string.IsNullOrEmpty(chunk))
                {
                    fullResponse.Append(chunk);
                    yield return chunk;
                }
            }
        }
        finally
        {
            stopwatch.Stop();
            httpResponse?.Dispose();

            var responseText = fullResponse.ToString();
            var outputTokens = _usageTracking.EstimateTokens(responseText);

            // Persist conversation + usage (only if we got something back)
            if (!string.IsNullOrWhiteSpace(responseText))
            {
                try
                {
                    _context.AIConversations.Add(new AIConversation
                    {
                        UserId = userId,
                        MessageText = dto.Message ?? string.Empty,
                        ResponseText = responseText,
                        CreatedAt = DateTime.UtcNow
                    });
                    await _usageTracking.LogRequestAsync(userId, AIRequestType.Chat,
                        inputTokens, outputTokens, stopwatch.ElapsedMilliseconds, true,
                        inputSizeBytes: inputBytes);
                    await _context.SaveChangesAsync(CancellationToken.None);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[AI STREAM] Failed to persist conversation: {ex.Message}");
                }
            }
        }
    }

    // Legacy overloads for backward compatibility (called without userId from LabService etc.)


    Task<string> IAIService.GenerateLabFeedbackAsync(string details, string labTitle, string labDescription)
        => GenerateLabFeedbackAsync(details, labTitle, labDescription, 0);
}

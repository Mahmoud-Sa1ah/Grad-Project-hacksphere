using System;
using System.Collections.Generic;

namespace PentestHub.API.Services;

/// <summary>
/// Maps tool names and scan profiles to pre-approved CLI argument sets.
/// Users NEVER pass raw CLI strings. They select a profile, and this class
/// returns the hardcoded safe arguments for that tool+mode+profile combination.
/// </summary>
public static class SecureArgumentMapper
{
    // ═══════════════════════════════════════════════════════════
    // Tool → Docker Image mapping  (trusted registry prefix required)
    // ═══════════════════════════════════════════════════════════
    public static readonly Dictionary<string, string> ToolDockerImages = new(StringComparer.OrdinalIgnoreCase)
    {
        // Web Security
        ["Nmap"] = "pentesthub/nmap-tool:latest",
        ["SQLMap"] = "pentesthub/sqlmap-tool:latest",
        ["ffuf"] = "pentesthub/ffuf-tool:latest",
        ["Dalfox"] = "pentesthub/dalfox-tool:latest",
        ["WhatWeb"] = "pentesthub/whatweb-tool:latest",

        // Network
        ["dig"] = "pentesthub/dig-tool:latest",
        ["dnsrecon"] = "pentesthub/dnsrecon-tool:latest",
        ["TestSSL"] = "pentesthub/testssl-tool:latest",

        // Recon
        ["Subfinder"] = "pentesthub/subfinder-tool:latest",
        ["Amass"] = "pentesthub/amass-tool:latest",
        ["TheHarvester"] = "pentesthub/theharvester-tool:latest",

        // Auth & Crypto
        ["John"] = "pentesthub/john-tool:latest",
        ["jwt-analyzer"] = "pentesthub/jwt-analyzer-tool:latest",
        ["crypto-toolkit"] = "pentesthub/crypto-toolkit:latest",

        // File Analysis
        ["strings"] = "pentesthub/strings-tool:latest",
        ["exiftool"] = "pentesthub/exiftool-tool:latest",
        ["file-signature"] = "pentesthub/file-signature-tool:latest",
        ["entropy-analyzer"] = "pentesthub/entropy-analyzer-tool:latest",
        ["pe-analyzer"] = "pentesthub/pe-analyzer-tool:latest",

        // API Security
        ["openapi-parser"] = "pentesthub/openapi-parser-tool:latest",
        ["graphql-checker"] = "pentesthub/graphql-checker-tool:latest",

        // DevSecOps
        ["Trivy"] = "pentesthub/trivy-tool:latest",
    };

    // ═══════════════════════════════════════════════════════════
    // Tool Category → Allowed Target Type
    // ═══════════════════════════════════════════════════════════
    public static readonly Dictionary<string, string> ToolTargetType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Nmap"] = "Network",
        ["SQLMap"] = "Web",
        ["ffuf"] = "Web",
        ["Dalfox"] = "Web",
        ["WhatWeb"] = "Web",
        ["dig"] = "DNS",
        ["dnsrecon"] = "DNS",
        ["TestSSL"] = "Web",
        ["Subfinder"] = "DNS",
        ["Amass"] = "DNS",
        ["TheHarvester"] = "DNS",
        ["John"] = "File",
        ["jwt-analyzer"] = "Data",
        ["crypto-toolkit"] = "Data",
        ["strings"] = "File",
        ["exiftool"] = "File",
        ["file-signature"] = "File",
        ["entropy-analyzer"] = "File",
        ["pe-analyzer"] = "File",
        ["openapi-parser"] = "Data",
        ["graphql-checker"] = "Web",
        ["Trivy"] = "Container",
    };

    // ═══════════════════════════════════════════════════════════
    // Tool → CLI flag used before the target (e.g. "-u" for ffuf)
    // Empty string = positional argument (no flag needed)
    // ═══════════════════════════════════════════════════════════
    public static readonly Dictionary<string, string> ToolTargetFlag = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Nmap"] = "",       // positional: nmap [args] target
        ["SQLMap"] = "-u",     // sqlmap -u http://target
        ["ffuf"] = "-u",     // ffuf -w wordlist -u http://target/FUZZ
        ["Dalfox"] = "url",    // dalfox url http://target
        ["WhatWeb"] = "",       // positional: whatweb target
        ["dig"] = "",       // positional: dig target
        ["dnsrecon"] = "-d",     // dnsrecon -d target
        ["TestSSL"] = "",       // positional: testssl target
        ["Subfinder"] = "-d",     // subfinder -d target
        ["Amass"] = "-d",     // amass enum -d target
        ["TheHarvester"] = "-d",     // theHarvester -d target
        ["John"] = "",       // positional: john file
        ["jwt-analyzer"] = "",       // positional
        ["crypto-toolkit"] = "",       // positional
        ["strings"] = "",       // positional
        ["exiftool"] = "",       // positional
        ["file-signature"] = "",       // positional
        ["entropy-analyzer"] = "",     // positional
        ["pe-analyzer"] = "",       // positional
        ["openapi-parser"] = "",       // positional
        ["graphql-checker"] = "",       // positional
        ["Trivy"] = "",       // positional: trivy image target
    };

    // ═══════════════════════════════════════════════════════════
    // Argument Profiles: Safe Mode
    // ═══════════════════════════════════════════════════════════
    private static readonly Dictionary<string, Dictionary<string, string>> SafeProfiles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Nmap"] = new()
        {
            ["Basic"] = "-sV -T3 -Pn --top-ports 100",
            ["Quick"] = "-sV -T3 -F",
            ["Default"] = "-sV -T3",
        },
        ["SQLMap"] = new()
        {
            ["Basic"] = "--batch --level=1 --risk=1 --threads=1 --timeout=30 --retries=2",
            ["Default"] = "--batch --level=1 --risk=1 --threads=1",
        },
        ["ffuf"] = new()
        {
            ["Basic"] = "-w /wordlists/common.txt -mc 200,301,302,403 -t 10 -rate 10 -timeout 10",
            ["Default"] = "-w /wordlists/common.txt -mc 200,301,302 -t 5 -rate 5",
        },
        ["Dalfox"] = new()
        {
            ["Basic"] = "--skip-bav --timeout 10 --delay 1 --only-discovery --no-color --no-spinner",
            ["Default"] = "--skip-bav --timeout 10 --only-discovery --no-color --no-spinner",
        },
        ["WhatWeb"] = new()
        {
            ["Basic"] = "-a 1 --no-errors",
            ["Default"] = "-a 1",
        },
        ["dig"] = new()
        {
            ["Basic"] = "+short +timeout=5 +tries=2",
            ["A"] = "A +short +timeout=5",
            ["MX"] = "MX +short +timeout=5",
            ["NS"] = "NS +short +timeout=5",
            ["Default"] = "+short +timeout=5",
        },
        ["dnsrecon"] = new()
        {
            ["Basic"] = "-t std --lifetime 10",
            ["Default"] = "-t std",
        },
        ["TestSSL"] = new()
        {
            ["Basic"] = "--fast --quiet",
            ["Default"] = "--fast",
        },
        ["Subfinder"] = new()
        {
            ["Basic"] = "-silent -timeout 60 -max-time 120",
            ["Default"] = "-silent -timeout 60",
        },
        ["Amass"] = new()
        {
            ["Basic"] = "enum -passive -timeout 3",
            ["Default"] = "enum -passive -timeout 2",
        },
        ["TheHarvester"] = new()
        {
            ["Basic"] = "-b all -l 100",
            ["Default"] = "-b all -l 50",
        },
        ["John"] = new()
        {
            ["Basic"] = "--format=raw-md5",
            ["Default"] = "",
        },
        ["jwt-analyzer"] = new()
        {
            ["Basic"] = "--check",
            ["Default"] = "--check",
        },
        ["crypto-toolkit"] = new()
        {
            ["Basic"] = "--analyze",
            ["Default"] = "--analyze",
        },
        ["strings"] = new()
        {
            ["Basic"] = "-n 6",
            ["Default"] = "",
        },
        ["exiftool"] = new()
        {
            ["Basic"] = "",
            ["Default"] = "",
        },
        ["file-signature"] = new()
        {
            ["Basic"] = "--check",
            ["Default"] = "--check",
        },
        ["entropy-analyzer"] = new()
        {
            ["Basic"] = "--analyze",
            ["Default"] = "--analyze",
        },
        ["pe-analyzer"] = new()
        {
            ["Basic"] = "--headers",
            ["Default"] = "--headers",
        },
        ["openapi-parser"] = new()
        {
            ["Basic"] = "--validate",
            ["Default"] = "--validate",
        },
        ["graphql-checker"] = new()
        {
            ["Basic"] = "--introspect",
            ["Default"] = "--introspect",
        },
        ["Trivy"] = new()
        {
            ["Basic"] = "image --severity LOW,MEDIUM,HIGH --timeout 300s",
            ["Default"] = "image --severity MEDIUM,HIGH",
        },
    };

    // ═══════════════════════════════════════════════════════════
    // Argument Profiles: Verified Mode (extended flags)
    // ═══════════════════════════════════════════════════════════
    private static readonly Dictionary<string, Dictionary<string, string>> VerifiedProfiles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Nmap"] = new()
        {
            ["Basic"] = "-sV -T3 -Pn --top-ports 1000",
            ["Deep"] = "-sV -sC -A -T4 -Pn",
            ["Default"] = "-sV -A -T4",
        },
        ["SQLMap"] = new()
        {
            ["Basic"] = "--batch --level=2 --risk=2 --threads=2 --timeout=30",
            ["Deep"] = "--batch --level=3 --risk=2 --threads=3 --timeout=60",
            ["Default"] = "--batch --level=2 --risk=2 --threads=2",
        },
        ["ffuf"] = new()
        {
            ["Basic"] = "-w /wordlists/common.txt -mc 200,204,301,302,307,401,403 -t 20 -rate 20 -timeout 15",
            ["Deep"] = "-w /wordlists/big.txt -mc all -t 30 -rate 30 -timeout 20 -recursion -recursion-depth 2",
            ["Default"] = "-w /wordlists/common.txt -mc 200,301,302,403 -t 15 -rate 15",
        },
        ["Dalfox"] = new()
        {
            ["Basic"] = "--timeout 15 --delay 1 --no-color --no-spinner",
            ["Deep"] = "--timeout 20 --follow-redirects --no-color --no-spinner",
            ["Default"] = "--timeout 15 --no-color --no-spinner",
        },
        ["WhatWeb"] = new()
        {
            ["Basic"] = "-a 3 --no-errors",
            ["Deep"] = "-a 4",
            ["Default"] = "-a 3",
        },
        ["dig"] = new()
        {
            ["Basic"] = "+short +timeout=10 +tries=3",
            ["ANY"] = "ANY +timeout=10",
            ["Default"] = "+timeout=10",
        },
        ["dnsrecon"] = new()
        {
            ["Basic"] = "-t std,brt --lifetime 20",
            ["Default"] = "-t std --lifetime 15",
        },
        ["TestSSL"] = new()
        {
            ["Basic"] = "--full",
            ["Default"] = "--full --quiet",
        },
        ["Subfinder"] = new()
        {
            ["Basic"] = "-silent -timeout 120 -max-time 300",
            ["Default"] = "-silent -timeout 120",
        },
        ["Amass"] = new()
        {
            ["Basic"] = "enum -passive -timeout 5",
            ["Default"] = "enum -passive -timeout 5",
        },
        ["TheHarvester"] = new()
        {
            ["Basic"] = "-b all -l 500",
            ["Default"] = "-b all -l 200",
        },
        ["John"] = new()
        {
            ["Basic"] = "--format=raw-md5 --max-run-time=120",
            ["Default"] = "--max-run-time=120",
        },
        ["jwt-analyzer"] = new()
        {
            ["Basic"] = "--check --crack",
            ["Default"] = "--check --crack",
        },
        ["crypto-toolkit"] = new()
        {
            ["Basic"] = "--analyze --verbose",
            ["Default"] = "--analyze --verbose",
        },
        ["strings"] = new()
        {
            ["Basic"] = "-a -n 4",
            ["Default"] = "-a",
        },
        ["exiftool"] = new()
        {
            ["Basic"] = "-all",
            ["Default"] = "-all",
        },
        ["file-signature"] = new()
        {
            ["Basic"] = "--check --deep",
            ["Default"] = "--check --deep",
        },
        ["entropy-analyzer"] = new()
        {
            ["Basic"] = "--analyze --sections",
            ["Default"] = "--analyze --sections",
        },
        ["pe-analyzer"] = new()
        {
            ["Basic"] = "--headers --imports --sections",
            ["Default"] = "--headers --imports",
        },
        ["openapi-parser"] = new()
        {
            ["Basic"] = "--validate --check-auth",
            ["Default"] = "--validate --check-auth",
        },
        ["graphql-checker"] = new()
        {
            ["Basic"] = "--introspect --check-dos",
            ["Default"] = "--introspect --check-dos",
        },
        ["Trivy"] = new()
        {
            ["Basic"] = "image --severity LOW,MEDIUM,HIGH,CRITICAL --timeout 300s",
            ["Default"] = "image --severity MEDIUM,HIGH,CRITICAL",
        },
    };


    // ═══════════════════════════════════════════════════════════
    // Public API: Get arguments for a tool+mode+profile
    // ═══════════════════════════════════════════════════════════
    public static string GetArguments(string toolName, string scanMode, string? scanProfile)
    {
        var profile = string.IsNullOrWhiteSpace(scanProfile) ? "Default" : scanProfile;

        Dictionary<string, Dictionary<string, string>> profiles;
        if (scanMode.Equals("Verified", StringComparison.OrdinalIgnoreCase))
            profiles = VerifiedProfiles;
        else
            profiles = SafeProfiles;

        if (!profiles.TryGetValue(toolName, out var toolProfiles))
            throw new InvalidOperationException($"SECURITY: No argument profiles defined for tool '{toolName}'.");

        if (!toolProfiles.TryGetValue(profile, out var args))
        {
            // Fallback to Default profile
            if (!toolProfiles.TryGetValue("Default", out args))
                throw new InvalidOperationException($"SECURITY: No profile '{profile}' or 'Default' found for tool '{toolName}'.");
        }

        return args;
    }

    /// <summary>
    /// Get the Docker image name for a given tool. Returns null if tool is not registered.
    /// </summary>
    public static string? GetDockerImage(string toolName)
    {
        return ToolDockerImages.TryGetValue(toolName, out var image) ? image : null;
    }

    /// <summary>
    /// Get the allowed target type for a tool (Web, DNS, File, etc.)
    /// </summary>
    public static string? GetTargetType(string toolName)
    {
        return ToolTargetType.TryGetValue(toolName, out var type) ? type : null;
    }

    /// <summary>
    /// Get the CLI flag to place before the target for a tool (e.g. "-u" for ffuf).
    /// Returns empty string for positional targets, null if tool is unknown.
    /// </summary>
    public static string? GetTargetFlag(string toolName)
    {
        return ToolTargetFlag.TryGetValue(toolName, out var flag) ? flag : null;
    }

    /// <summary>
    /// Returns the list of available profiles for a tool+mode combination.
    /// </summary>
    public static List<string> GetAvailableProfiles(string toolName, string scanMode)
    {
        var profiles = scanMode.Equals("Verified", StringComparison.OrdinalIgnoreCase)
            ? VerifiedProfiles : SafeProfiles;

        return profiles.TryGetValue(toolName, out var toolProfiles)
            ? toolProfiles.Keys.ToList()
            : new List<string>();
    }
}

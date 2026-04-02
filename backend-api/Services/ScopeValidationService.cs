using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PentestHub.API.Data;
using PentestHub.API.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace PentestHub.API.Services;

public class ScopeValidationService : IScopeValidationService
{
    private readonly ApplicationDbContext _context;
    private readonly HashSet<string> _serverAddresses;

    // Blocked URI schemes
    private static readonly string[] BlockedSchemes = { "file://", "ftp://", "gopher://", "dict://", "ldap://", "tftp://" };

    public ScopeValidationService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;

        // Build the set of addresses that identify THIS server.
        // Always include localhost variants; optionally add the public IP/domain from config.
        _serverAddresses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "localhost",
            "127.0.0.1",
            "::1"
        };

        // Read additional server addresses from config: "Server:PublicAddresses" = "192.168.1.50,pentesthub.com"
        var publicAddresses = configuration["Server:PublicAddresses"];
        if (!string.IsNullOrWhiteSpace(publicAddresses))
        {
            foreach (var addr in publicAddresses.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                _serverAddresses.Add(addr);
            }
        }
    }

    public async Task<ScopeValidationResult> ValidateTargetAsync(int userId, string target, string scanMode)
    {
        if (string.IsNullOrWhiteSpace(target))
            throw new UnauthorizedAccessException("SCOPE DENIED: Target cannot be empty.");

        var cleanTarget = target.Trim();

        // ── STEP 1: Block dangerous URI schemes (SSRF prevention) ──
        foreach (var scheme in BlockedSchemes)
        {
            if (cleanTarget.StartsWith(scheme, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException($"SCOPE DENIED: Blocked URI scheme '{scheme}' detected.");
        }

        // ── STEP 2: Extract host, port, and path+query from target ──
        string host;
        int? port = null;
        string pathAndQuery = ""; // Preserve path+query for URL rewriting (e.g., /search?q=admin)
        try
        {
            if (cleanTarget.Contains("://"))
            {
                var uri = new Uri(cleanTarget);
                host = uri.Host;
                port = uri.IsDefaultPort ? null : uri.Port;
                pathAndQuery = uri.PathAndQuery; // e.g., "/search?q=admIn"
            }
            else
            {
                var parts = cleanTarget.Split(':');
                host = parts[0];
                if (parts.Length > 1 && int.TryParse(parts[1], out var parsedPort))
                    port = parsedPort;
            }
        }
        catch
        {
            throw new UnauthorizedAccessException("SCOPE DENIED: Invalid target format.");
        }

        // ── STEP 3: Smart Server Self-Recognition ──
        // When a user pastes http://{ServerIP}:{Port} (the URL from their browser),
        // we detect that the host is OUR server and look up the ExternalPort in
        // ActiveLabInstances. This gives a unified UX: one URL for browser + tools.
        if (_serverAddresses.Contains(host) && port.HasValue)
        {
            var serverLab = await _context.ActiveLabInstances
                .FirstOrDefaultAsync(l => l.UserId == userId
                                          && l.IsActive
                                          && l.Expiration > DateTime.UtcNow
                                          && l.ExternalPort == port.Value);

            if (serverLab != null)
            {
                return new ScopeValidationResult
                {
                    IsAllowed = true,
                    ResolvedIP = "targetlab",
                    TargetType = "Lab",
                    SanitizedTarget = $"http://targetlab:{serverLab.Port}{pathAndQuery}",
                    MatchedLabPort = serverLab.Port,
                    DockerNetworkName = serverLab.DockerNetworkName
                };
            }

            // Port exists but no matching lab → block (don't let users scan random server ports)
            throw new UnauthorizedAccessException(
                $"SCOPE DENIED: Port {port.Value} is not an active lab for your account.");
        }

        // ── STEP 4: Block raw IP unless it matches an active lab or verified domain ──
        if (IPAddress.TryParse(host, out var directIp))
        {
            // 4a. Check if this exact IP+port is an active lab for this user  
            var labMatch = await MatchActiveLabByIpAsync(userId, host, port);
            if (labMatch != null)
            {
                return new ScopeValidationResult
                {
                    IsAllowed = true,
                    ResolvedIP = host,
                    TargetType = "Lab",
                    SanitizedTarget = cleanTarget,
                    MatchedLabPort = labMatch.Port
                };
            }

            // 4b. Check if exact IP is directly verified by the user (ANY scan mode)
            var directVerified = await _context.DomainVerifications
                .AnyAsync(v => v.UserId == userId && v.DomainName == host && v.Status == VerificationStatus.Verified);
            if (directVerified)
            {
                ValidateIPNotInternal(directIp);
                return new ScopeValidationResult
                {
                    IsAllowed = true,
                    ResolvedIP = host,
                    TargetType = "Verified",
                    SanitizedTarget = cleanTarget
                };
            }

            // 4c. Reverse-resolve: check if this IP belongs to any of the user's verified domains
            var verifiedDomains = await _context.DomainVerifications
                .Where(v => v.UserId == userId && v.Status == VerificationStatus.Verified)
                .Select(v => v.DomainName)
                .ToListAsync();

            foreach (var domain in verifiedDomains)
            {
                // Skip entries that are already IPs (handled above)
                if (IPAddress.TryParse(domain, out _)) continue;

                try
                {
                    var addresses = await Dns.GetHostAddressesAsync(domain);
                    if (addresses.Any(a => a.ToString() == host))
                    {
                        ValidateIPNotInternal(directIp);
                        return new ScopeValidationResult
                        {
                            IsAllowed = true,
                            ResolvedIP = host,
                            TargetType = "Verified",
                            SanitizedTarget = cleanTarget
                        };
                    }
                }
                catch { /* DNS resolution failed for this domain, skip */ }
            }

            throw new UnauthorizedAccessException("SCOPE DENIED: Raw IP addresses are not allowed unless they match an active lab or verified domain.");
        }

        // ── STEP 5: Check Active Lab Instance (exact domain + port + user binding) ──
        var activeLab = await _context.ActiveLabInstances
            .FirstOrDefaultAsync(l => l.UserId == userId
                                      && l.IsActive
                                      && l.Expiration > DateTime.UtcNow
                                      && (l.Domain.ToLower() == host.ToLower() || host.ToLower() == "localhost")
                                      && (port == null || l.Port == port || l.ExternalPort == port));

        if (activeLab != null)
        {
            return new ScopeValidationResult
            {
                IsAllowed = true,
                ResolvedIP = "targetlab", // Tools must target the container alias
                TargetType = "Lab",
                SanitizedTarget = $"http://targetlab:{activeLab.Port}{pathAndQuery}",
                MatchedLabPort = activeLab.Port,
                DockerNetworkName = activeLab.DockerNetworkName
            };
        }

        // ── STEP 5: Check Global Whitelist (database-driven) ──
        var isWhitelisted = await _context.GlobalTargetWhitelist
            .AnyAsync(w => w.IsActive && w.Domain.ToLower() == host.ToLower());

        if (isWhitelisted)
        {
            var resolvedIp = await DoubleDnsResolveAsync(host);
            return new ScopeValidationResult
            {
                IsAllowed = true,
                ResolvedIP = resolvedIp,
                TargetType = "Whitelist",
                SanitizedTarget = cleanTarget
            };
        }

        // ── STEP 6: Check Verified Domains ──
        var isVerified = await _context.DomainVerifications
            .AnyAsync(v => v.UserId == userId
                           && v.DomainName.ToLower() == host.ToLower()
                           && v.Status == VerificationStatus.Verified);

        if (isVerified)
        {
            if (scanMode.Equals("Safe", StringComparison.OrdinalIgnoreCase))
            {
                // Safe mode is allowed on verified domains with limited flags
            }

            var resolvedIp = await DoubleDnsResolveAsync(host);
            return new ScopeValidationResult
            {
                IsAllowed = true,
                ResolvedIP = resolvedIp,
                TargetType = "Verified",
                SanitizedTarget = cleanTarget
            };
        }

        // ── DEFAULT: DENY ──
        throw new UnauthorizedAccessException(
            $"SCOPE DENIED: '{target}' is not in your active labs, global whitelist, or verified domains.");
    }


    // ═══════════════════════════════════════════════════════════
    // DNS Rebinding Prevention: Double DNS Resolution
    // ═══════════════════════════════════════════════════════════
    private async Task<string> DoubleDnsResolveAsync(string hostname)
    {
        // First resolve
        var firstResolve = await ResolveSingleAsync(hostname);
        ValidateIPNotInternal(firstResolve);

        // Small delay to catch rebinding
        await Task.Delay(50);

        // Second resolve
        var secondResolve = await ResolveSingleAsync(hostname);
        ValidateIPNotInternal(secondResolve);

        // If IPs don't match, potential rebinding attack
        if (!firstResolve.Equals(secondResolve))
        {
            throw new UnauthorizedAccessException(
                $"SCOPE DENIED: DNS rebinding detected for '{hostname}'. First resolve: {firstResolve}, Second resolve: {secondResolve}");
        }

        return firstResolve.ToString();
    }

    private static async Task<IPAddress> ResolveSingleAsync(string hostname)
    {
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(hostname);
            var ipv4 = addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
            return ipv4 ?? throw new UnauthorizedAccessException($"SCOPE DENIED: Cannot resolve '{hostname}' to an IPv4 address.");
        }
        catch (SocketException)
        {
            throw new UnauthorizedAccessException($"SCOPE DENIED: DNS resolution failed for '{hostname}'.");
        }
    }


    // ═══════════════════════════════════════════════════════════
    // IP Validation: Block ALL internal/dangerous ranges
    // ═══════════════════════════════════════════════════════════
    private static void ValidateIPNotInternal(IPAddress ip)
    {
        var bytes = ip.GetAddressBytes();

        // IPv6 loopback
        if (ip.Equals(IPAddress.IPv6Loopback))
            throw new UnauthorizedAccessException("SCOPE DENIED: IPv6 loopback is blocked.");

        // IPv4 checks
        if (ip.AddressFamily == AddressFamily.InterNetwork)
        {
            // 127.0.0.0/8 - Loopback
            if (bytes[0] == 127)
                throw new UnauthorizedAccessException("SCOPE DENIED: Loopback address (127.x.x.x) is blocked.");

            // 10.0.0.0/8 - Private
            if (bytes[0] == 10)
                throw new UnauthorizedAccessException("SCOPE DENIED: Private range (10.x.x.x) is blocked.");

            // 172.16.0.0/12 - Private (INCLUDES Docker bridge 172.17.x.x, 172.18.x.x, etc.)
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
                throw new UnauthorizedAccessException("SCOPE DENIED: Private/Docker range (172.16-31.x.x) is blocked.");

            // 192.168.0.0/16 - Private
            if (bytes[0] == 192 && bytes[1] == 168)
                throw new UnauthorizedAccessException("SCOPE DENIED: Private range (192.168.x.x) is blocked.");

            // 169.254.0.0/16 - Link-Local / Cloud Metadata
            if (bytes[0] == 169 && bytes[1] == 254)
                throw new UnauthorizedAccessException("SCOPE DENIED: Metadata/link-local range (169.254.x.x) is blocked.");

            // 0.0.0.0
            if (bytes[0] == 0)
                throw new UnauthorizedAccessException("SCOPE DENIED: Invalid address (0.0.0.0) is blocked.");
        }
    }


    // ═══════════════════════════════════════════════════════════
    // Active Lab IP Matching
    // ═══════════════════════════════════════════════════════════
    private async Task<ActiveLabInstance?> MatchActiveLabByIpAsync(int userId, string ip, int? port)
    {
        return await _context.ActiveLabInstances
            .FirstOrDefaultAsync(l => l.UserId == userId
                                      && l.IsActive
                                      && l.Expiration > DateTime.UtcNow
                                      && l.Domain == ip
                                      && (port == null || l.Port == port));
    }
}

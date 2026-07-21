using System.Security.Cryptography;
using System.Text;

namespace AegisFlow.Api.Middleware;

/// <summary>
/// Her API isteğine kriptografik fingerprint ekleyen middleware.
/// İstek zaman damgası, yol ve kullanıcı bilgisinden SHA256 parmak izi üretir.
/// Forensic audit trail için kullanılır.
/// </summary>
public class RequestFingerprintMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestFingerprintMiddleware> _logger;

    public RequestFingerprintMiddleware(RequestDelegate next, ILogger<RequestFingerprintMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var timestamp = DateTime.UtcNow.ToString("O");
        var path = context.Request.Path.Value ?? "/";
        var method = context.Request.Method;
        var userAgent = context.Request.Headers.UserAgent.FirstOrDefault() ?? "unknown";
        var remoteIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var fingerprintPayload = $"{timestamp}|{method}|{path}|{remoteIp}|{userAgent}";
        var fingerprint = ComputeFingerprint(fingerprintPayload);

        // Response header'a fingerprint ekle
        context.Response.Headers["X-SG-Request-Fingerprint"] = fingerprint;
        context.Response.Headers["X-SG-Request-Timestamp"] = timestamp;

        _logger.LogDebug(
            "Request fingerprint: {Fingerprint} method={Method} path={Path}",
            fingerprint[..16], method, path);

        await _next(context);
    }

    private static string ComputeFingerprint(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

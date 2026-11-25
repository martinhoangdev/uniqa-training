namespace UsersApi.Api.Auth;

/// <summary>Structured logs for rejected access. Never logs the token itself.</summary>
internal static partial class AuthLog
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Rejected token for {Method} {Path}: {Reason}")]
    public static partial void TokenRejected(ILogger logger, string method, string path, string reason);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Forbidden {Method} {Path} for caller {CallerId}")]
    public static partial void Forbidden(ILogger logger, string method, string path, string? callerId);
}

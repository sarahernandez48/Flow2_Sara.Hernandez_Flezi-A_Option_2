namespace TaskToDo.Api.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public const string SubjectClaim = "sub";
    public const string UserNameClaim = "name";
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpiryMinutes { get; init; }
    public string? SigningKey { get; init; }
}

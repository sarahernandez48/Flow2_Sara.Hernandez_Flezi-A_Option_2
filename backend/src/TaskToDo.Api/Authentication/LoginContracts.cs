namespace TaskToDo.Api.Authentication;

public sealed record LoginRequest(string? UserName);

public sealed record LoginResponse(
    string AccessToken,
    Guid UserId,
    string UserName,
    DateTimeOffset ExpiresAt);

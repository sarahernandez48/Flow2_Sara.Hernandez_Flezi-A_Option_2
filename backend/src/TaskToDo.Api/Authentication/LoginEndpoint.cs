using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace TaskToDo.Api.Authentication;

public static class LoginEndpoint
{
    public static IEndpointRouteBuilder MapDevelopmentLoginEndpoint(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/auth/login", HandleLogin)
            .AllowAnonymous()
            .WithTags("Authentication")
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return endpoints;
    }

    private static IResult HandleLogin(LoginRequest? request, JwtTokenService tokenService)
    {
        if (string.IsNullOrWhiteSpace(request?.UserName))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(LoginRequest.UserName)] = ["UserName is required."]
            });
        }

        var user = DevelopmentUsers.FindByUserName(request.UserName.Trim());
        if (user is null)
        {
            return TypedResults.Unauthorized();
        }

        var issuedToken = tokenService.CreateToken(user);
        return TypedResults.Ok(new LoginResponse(
            issuedToken.AccessToken,
            user.Id,
            user.UserName,
            issuedToken.ExpiresAt));
    }
}

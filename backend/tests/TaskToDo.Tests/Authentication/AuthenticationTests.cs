using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskToDo.Api.Authentication;
using Xunit;

namespace TaskToDo.Tests.Authentication;

public sealed class AuthenticationTests
{
    private const string SigningKey = "test-signing-key-that-is-at-least-256-bits-long";

    [Fact]
    public void Development_users_have_stable_unique_identities()
    {
        var users = DevelopmentUsers.All;

        Assert.Equal(3, users.Count);
        Assert.Equal(users.Count, users.Select(user => user.Id).Distinct().Count());
        Assert.Contains(users, user => user.UserName == "alice");
        Assert.Contains(users, user => user.UserName == "bob");
        Assert.Contains(users, user => user.UserName == "charlie");
    }

    [Fact]
    public void Issued_token_contains_only_the_authenticated_user_identity()
    {
        var user = DevelopmentUsers.FindByUserName("alice")!;
        var service = new JwtTokenService(Options.Create(CreateOptions()));

        var issued = service.CreateToken(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(user.Id.ToString(), token.Claims.Single(claim => claim.Type == JwtOptions.SubjectClaim).Value);
        Assert.Equal(user.UserName, token.Claims.Single(claim => claim.Type == JwtOptions.UserNameClaim).Value);
        Assert.DoesNotContain(token.Claims, claim => claim.Type.Equals("ownerId", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Current_user_is_derived_from_subject_and_name_claims()
    {
        var user = DevelopmentUsers.FindByUserName("bob")!;
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(JwtOptions.SubjectClaim, user.Id.ToString()),
            new Claim(JwtOptions.UserNameClaim, user.UserName)
        ], "Bearer"));

        var found = CurrentUser.TryFromPrincipal(principal, out var currentUser);

        Assert.True(found);
        Assert.Equal(user.Id, currentUser!.Id);
        Assert.Equal(user.UserName, currentUser.UserName);
    }

    [Fact]
    public void Jwt_validation_rejects_wrong_issuer_audience_and_expired_tokens()
    {
        var service = new JwtTokenService(Options.Create(CreateOptions()));
        var issued = service.CreateToken(DevelopmentUsers.All[0]);
        var handler = new JwtSecurityTokenHandler();
        var validation = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "TaskToDo.Api",
            ValidateAudience = true,
            ValidAudience = "TaskToDo.Web",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey))
        };

        var principal = handler.ValidateToken(issued.AccessToken, validation, out _);

        Assert.Equal("alice", principal.FindFirstValue(JwtOptions.UserNameClaim));
        Assert.Throws<SecurityTokenInvalidIssuerException>(() => handler.ValidateToken(
            ReplaceToken(issued.AccessToken, issuer: "wrong-issuer"), validation, out _));
        Assert.Throws<SecurityTokenInvalidAudienceException>(() => handler.ValidateToken(
            ReplaceToken(issued.AccessToken, audience: "wrong-audience"), validation, out _));
        Assert.Throws<SecurityTokenExpiredException>(() => handler.ValidateToken(
            ReplaceToken(issued.AccessToken, expiresAt: DateTime.UtcNow.AddMinutes(-1)), validation, out _));
    }

    private static JwtOptions CreateOptions() => new()
    {
        Issuer = "TaskToDo.Api",
        Audience = "TaskToDo.Web",
        ExpiryMinutes = 60,
        SigningKey = SigningKey
    };

    private static string ReplaceToken(
        string token,
        string? issuer = null,
        string? audience = null,
        DateTime? expiresAt = null)
    {
        var original = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)),
            SecurityAlgorithms.HmacSha256);
        var replacement = new JwtSecurityToken(
            issuer ?? original.Issuer,
            audience ?? original.Audiences.Single(),
            original.Claims.Where(claim =>
                claim.Type is not JwtRegisteredClaimNames.Iss
                    and not JwtRegisteredClaimNames.Aud),
            expiresAt is null ? original.ValidFrom : expiresAt.Value.AddMinutes(-2),
            expiresAt ?? original.ValidTo,
            credentials);

        return new JwtSecurityTokenHandler().WriteToken(replacement);
    }
}

using System.Security.Claims;

namespace TaskToDo.Api.Authentication;

public sealed record CurrentUser(Guid Id, string UserName)
{
    public static bool TryFromPrincipal(ClaimsPrincipal principal, out CurrentUser? currentUser)
    {
        var idValue = principal.FindFirstValue(JwtOptions.SubjectClaim)
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var userName = principal.FindFirstValue(JwtOptions.UserNameClaim)
            ?? principal.Identity?.Name;

        if (!Guid.TryParse(idValue, out var id) || string.IsNullOrWhiteSpace(userName))
        {
            currentUser = null;
            return false;
        }

        currentUser = new CurrentUser(id, userName);
        return true;
    }
}

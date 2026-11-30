namespace TaskToDo.Api.Authentication;

public sealed record DevelopmentUser(Guid Id, string UserName);

public static class DevelopmentUsers
{
    private static readonly IReadOnlyList<DevelopmentUser> Users =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "alice"),
        new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "bob"),
        new(Guid.Parse("33333333-3333-3333-3333-333333333333"), "charlie")
    ];

    public static IReadOnlyList<DevelopmentUser> All => Users;

    public static DevelopmentUser? FindByUserName(string userName) =>
        Users.FirstOrDefault(user =>
            string.Equals(user.UserName, userName, StringComparison.OrdinalIgnoreCase));
}

namespace Movie.Core.Rules;

// Rollernas namn på ett ställe, så att de stavas likadant i token, databas och [Authorize].
public static class RoleNames
{
    public const string Admin = "Admin";
    public const string User = "User";

    public static readonly IReadOnlyList<string> All = [Admin, User];
}

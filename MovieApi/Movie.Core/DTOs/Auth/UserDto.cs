namespace Movie.Core.DTOs.Auth;

/// <summary>
/// An account, as the API returns it.
/// </summary>
public class UserDto
{
    /// <summary>The email address of the account.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>The full name, if there is one.</summary>
    public string? FullName { get; set; }

    /// <summary>The roles of the account, for example User.</summary>
    public IReadOnlyList<string> Roles { get; set; } = [];
}

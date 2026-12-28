namespace Movie.Core.DTOs.Auth;

/// <summary>
/// The answer to a successful login.
/// </summary>
public class TokenDto
{
    /// <summary>The JWT. Send it in the header "Authorization: Bearer {token}".</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>When the token stops working (UTC). After that you have to log in again.</summary>
    public DateTime ExpiresAt { get; set; }
}

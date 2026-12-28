using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs.Auth;

/// <summary>
/// The data you send to log in.
/// </summary>
public class LoginDto
{
    /// <summary>The email address or the user name of the account, for example admin.</summary>
    [Required]
    public string Email { get; set; } = string.Empty;

    /// <summary>The password of the account.</summary>
    [Required]
    public string Password { get; set; } = string.Empty;
}

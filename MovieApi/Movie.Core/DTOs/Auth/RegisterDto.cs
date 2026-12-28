using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs.Auth;

/// <summary>
/// The data you send to create an account.
/// </summary>
public class RegisterDto
{
    /// <summary>The email address you log in with, at most 256 characters.</summary>
    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    /// <summary>The password: at least 8 characters, with an uppercase letter, a lowercase letter and a digit.</summary>
    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Your full name, at most 100 characters. Optional.</summary>
    [StringLength(100)]
    public string? FullName { get; set; }
}

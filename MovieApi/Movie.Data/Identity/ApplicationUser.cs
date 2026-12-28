using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Movie.Data.Identity;

// Användaren som Identity sparar i tabellen AspNetUsers. Lösenordet sparas bara som en hash.
public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? FullName { get; set; }
}

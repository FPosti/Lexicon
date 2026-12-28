namespace Movie.Core.DomainContracts;

// Döljer Identity för tjänsterna, på samma sätt som övriga repositories döljer EF Core.
public interface IUserAccountRepository
{
    Task<UserAccount?> GetByEmailAsync(string email);

    // login är en e-postadress eller ett användarnamn.
    Task<UserAccount?> GetByLoginAsync(string login);
    Task<bool> CheckPasswordAsync(string login, string password);

    // Sparar kontot och rollen tillsammans. Kastar ConflictException om e-postadressen hann registreras av någon annan.
    // Returnerar felen från lösenordsreglerna. En tom lista betyder att användaren skapades.
    Task<IReadOnlyList<string>> CreateAsync(string email, string? fullName, string password, string role);
}

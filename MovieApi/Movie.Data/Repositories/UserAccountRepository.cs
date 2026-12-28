using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Exceptions;
using Movie.Data.Identity;

namespace Movie.Data.Repositories;

public class UserAccountRepository : IUserAccountRepository
{
    // SQL Servers felnummer när ett värde redan finns i ett unikt index eller en nyckel.
    private const int DuplicateIndexErrorNumber = 2601;
    private const int DuplicateKeyErrorNumber = 2627;

    private readonly MovieApiContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserAccountRepository(MovieApiContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<UserAccount?> GetByEmailAsync(string email)
    {
        return await ToUserAccountAsync(await _userManager.FindByEmailAsync(email));
    }

    public async Task<UserAccount?> GetByLoginAsync(string login)
    {
        return await ToUserAccountAsync(await FindByLoginAsync(login));
    }

    private async Task<ApplicationUser?> FindByLoginAsync(string login)
    {
        return await _userManager.FindByEmailAsync(login) ?? await _userManager.FindByNameAsync(login);
    }

    private async Task<UserAccount?> ToUserAccountAsync(ApplicationUser? user)
    {
        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return new UserAccount(user.Id, user.Email!, user.FullName, roles.ToList());
    }

    public async Task<bool> CheckPasswordAsync(string login, string password)
    {
        // Identity jämför lösenordet med hashen i databasen.
        var user = await FindByLoginAsync(login);
        return user is not null && await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task<IReadOnlyList<string>> CreateAsync(string email, string? fullName, string password, string role)
    {
        var user = new ApplicationUser { UserName = email, Email = email, FullName = fullName };

        // Identity använder samma DbContext. Rollen sparas därför i samma steg som användaren,
        // så att ett konto aldrig blir utan roll.
        var normalizedRole = _userManager.NormalizeName(role);
        var roleId = await _context.Roles
            .Where(r => r.NormalizedName == normalizedRole)
            .Select(r => r.Id)
            .SingleAsync();
        var roleLink = _context.UserRoles.Add(new IdentityUserRole<string> { UserId = user.Id, RoleId = roleId });

        try
        {
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                // Kontot skapades inte, så rollen får inte heller sparas.
                roleLink.State = EntityState.Detached;
            }

            // Två anrop med samma adress kom nästan samtidigt, och Identity hann se det första kontot.
            if (result.Errors.Any(IsDuplicateAccount))
            {
                throw AccountExists(email);
            }

            return result.Errors.Select(error => error.Description).ToList();
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException
            { Number: DuplicateIndexErrorNumber or DuplicateKeyErrorNumber })
        {
            // Anropen kom exakt samtidigt. Databasens unika index släpper bara igenom det första.
            throw AccountExists(email);
        }
    }

    private static bool IsDuplicateAccount(IdentityError error) =>
        error.Code is nameof(IdentityErrorDescriber.DuplicateUserName) or nameof(IdentityErrorDescriber.DuplicateEmail);

    private static ConflictException AccountExists(string email) =>
        new($"An account with the email \"{email}\" already exists.");
}

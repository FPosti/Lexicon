using Movie.Core.DomainContracts;

namespace Movie.Services.Tests.Fakes;

// Lösenorden ligger i klartext här eftersom det bara är testdata i minnet.
internal sealed class FakeUserAccountRepository : IUserAccountRepository
{
    private readonly Dictionary<string, (UserAccount Account, string Password)> _users =
        new(StringComparer.OrdinalIgnoreCase);

    // Fel som CreateAsync ska svara med, till exempel när lösenordet är för svagt.
    public List<string> CreateErrors { get; } = [];

    public void Add(string email, string password, params string[] roles) =>
        _users[email] = (new UserAccount(Guid.NewGuid().ToString(), email, null, roles), password);

    public Task<UserAccount?> GetByEmailAsync(string email) =>
        Task.FromResult(_users.TryGetValue(email, out var user) ? user.Account : null);

    // Användarnamn som pekar på en e-postadress.
    public Dictionary<string, string> UserNames { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Task<UserAccount?> GetByLoginAsync(string login) => GetByEmailAsync(ToEmail(login));

    public Task<bool> CheckPasswordAsync(string login, string password) =>
        Task.FromResult(_users.TryGetValue(ToEmail(login), out var user) && user.Password == password);

    private string ToEmail(string login) => UserNames.GetValueOrDefault(login, login);

    public Task<IReadOnlyList<string>> CreateAsync(string email, string? fullName, string password, string role)
    {
        if (CreateErrors.Count == 0)
        {
            Add(email, password, role);
        }

        return Task.FromResult<IReadOnlyList<string>>(CreateErrors);
    }
}

using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Auth;
using Movie.Core.Exceptions;
using Movie.Core.Rules;
using Movie.Services.Tests.Fakes;

namespace Movie.Services.Tests;

public class AuthServiceTests
{
    private const string Email = "anna@example.com";
    private const string Password = "Test12345";

    private readonly FakeUserAccountRepository _users = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_users, new StubTokenService());
    }

    [Fact]
    public async Task RegisterAsync_NewEmail_CreatesAccountWithRoleUser()
    {
        var result = await _service.RegisterAsync(new RegisterDto { Email = Email, Password = Password, FullName = "Anna" });

        Assert.Equal(Email, result.Email);
        Assert.Equal([RoleNames.User], result.Roles);
        Assert.Equal([RoleNames.User], (await _users.GetByEmailAsync(Email))!.Roles);
    }

    [Fact]
    public async Task RegisterAsync_EmailExists_ThrowsConflict()
    {
        _users.Add(Email, Password, RoleNames.User);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.RegisterAsync(new RegisterDto { Email = Email.ToUpperInvariant(), Password = Password }));
    }

    [Fact]
    public async Task RegisterAsync_WeakPassword_ThrowsBadRequestWithReasons()
    {
        _users.CreateErrors.AddRange(["Too short.", "Needs a digit."]);

        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.RegisterAsync(new RegisterDto { Email = Email, Password = "abc" }));

        Assert.Equal("Too short. Needs a digit.", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_RightPassword_ReturnsTokenForThatUser()
    {
        _users.Add(Email, Password, RoleNames.User);

        var result = await _service.LoginAsync(new LoginDto { Email = Email, Password = Password });

        Assert.Equal($"token for {Email}", result.Token);
    }

    [Fact]
    public async Task LoginAsync_UserNameInsteadOfEmail_ReturnsTokenForThatUser()
    {
        _users.Add(Email, Password, RoleNames.Admin);
        _users.UserNames["admin"] = Email;

        var result = await _service.LoginAsync(new LoginDto { Email = "admin", Password = Password });

        Assert.Equal($"token for {Email}", result.Token);
    }

    [Fact]
    public async Task LoginAsync_WrongPasswordOrUnknownEmail_GivesTheSameError()
    {
        _users.Add(Email, Password, RoleNames.User);

        var wrongPassword = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.LoginAsync(new LoginDto { Email = Email, Password = "Wrong12345" }));
        var unknownEmail = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.LoginAsync(new LoginDto { Email = "nobody@example.com", Password = Password }));

        Assert.Equal(wrongPassword.Message, unknownEmail.Message);
    }

    private sealed class StubTokenService : ITokenService
    {
        public TokenDto CreateToken(UserAccount user) => new() { Token = $"token for {user.Email}" };
    }
}

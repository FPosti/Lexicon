using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Auth;
using Movie.Core.Exceptions;
using Movie.Core.Rules;

namespace Movie.Services;

public class AuthService : IAuthService
{
    private readonly IUserAccountRepository _users;
    private readonly ITokenService _tokens;

    public AuthService(IUserAccountRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        if (await _users.GetByEmailAsync(dto.Email) is not null)
        {
            throw new ConflictException($"An account with the email \"{dto.Email}\" already exists.");
        }

        // Nya konton får alltid rollen User. Klienten kan inte välja roll själv.
        var errors = await _users.CreateAsync(dto.Email, dto.FullName, dto.Password, RoleNames.User);
        if (errors.Count > 0)
        {
            throw new BadRequestException(string.Join(" ", errors));
        }

        return new UserDto { Email = dto.Email, FullName = dto.FullName, Roles = [RoleNames.User] };
    }

    public async Task<TokenDto> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByLoginAsync(dto.Email);

        // Samma svar oavsett vad som är fel, så att ingen kan ta reda på vilka konton som finns.
        if (user is null || !await _users.CheckPasswordAsync(dto.Email, dto.Password))
        {
            throw new UnauthorizedException("The email, user name or password is wrong.");
        }

        return _tokens.CreateToken(user);
    }
}

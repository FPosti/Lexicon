using Movie.Core.DTOs.Auth;

namespace Movie.Contracts;

public interface IAuthService
{
    Task<UserDto> RegisterAsync(RegisterDto dto);
    Task<TokenDto> LoginAsync(LoginDto dto);
}

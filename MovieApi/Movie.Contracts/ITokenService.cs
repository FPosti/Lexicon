using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Auth;

namespace Movie.Contracts;

public interface ITokenService
{
    TokenDto CreateToken(UserAccount user);
}

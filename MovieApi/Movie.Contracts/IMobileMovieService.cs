using Movie.Core.DTOs;
using Movie.Core.DTOs.Mobile;

namespace Movie.Contracts;

// Filmer anpassade för mobilappen (API-version 2).
public interface IMobileMovieService
{
    Task<PagedResult<MobileMovieCardDto>> GetMoviesAsync(MovieQueryParameters parameters);
    Task<MobileMovieDto> GetMovieAsync(int id);
}

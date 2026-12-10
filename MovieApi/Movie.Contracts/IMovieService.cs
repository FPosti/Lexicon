using Movie.Core.DTOs;

namespace Movie.Contracts;

public interface IMovieService
{
    Task<PagedResult<MovieDto>> GetMoviesAsync(MovieQueryParameters parameters);
    Task<MovieDto> GetMovieAsync(int id);
    Task<MovieDetailDto> GetMovieDetailsAsync(int id);
    Task<MovieDto> CreateMovieAsync(MovieCreateDto dto);
    Task UpdateMovieAsync(int id, MovieUpdateDto dto);
    Task<bool> PatchMovieAsync(int id, Func<MoviePatchDto, bool> applyAndValidate);
    Task DeleteMovieAsync(int id);
}

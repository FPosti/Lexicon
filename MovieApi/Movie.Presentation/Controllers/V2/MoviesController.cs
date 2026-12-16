using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;

namespace Movie.Presentation.Controllers.V2;

// Version 2 ligger i en egen controller så att version 1 lämnas orörd.
// Endast versionerade adresser finns här: /api/v2/movies/...
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/movies")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _services;

    public MoviesController(IServiceManager services)
    {
        _services = services;
    }

    // I v2 returnerar GET /api/v2/movies/{id} hela detaljsvaret
    // (synopsis, budget, recensioner och skådespelare) i stället för den korta MovieDto.
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDetailDto>> GetMovie(int id)
    {
        return Ok(await _services.Movies.GetMovieDetailsAsync(id));
    }
}

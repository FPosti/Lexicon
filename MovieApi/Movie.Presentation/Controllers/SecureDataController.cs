using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Movie.Presentation.Controllers;

/// <summary>
/// A protected endpoint from the JWT lab, for testing that a token works.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/securedata")]
[Authorize] // Kräver att användaren har ett giltigt JWT
[ApiController]
public class SecureDataController : ControllerBase
{
    /// <summary>
    /// Returns a greeting if you are logged in.
    /// </summary>
    /// <returns>A message with the name of the logged in user.</returns>
    /// <response code="200">The token is valid.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetSecureData()
    {
        return Ok(new { Message = $"Grattis {User.Identity?.Name}, du har nått en skyddad endpoint!" });
    }
}

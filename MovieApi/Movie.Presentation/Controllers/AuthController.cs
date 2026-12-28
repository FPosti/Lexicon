using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs.Auth;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Create an account and log in.
/// </summary>
// Samma inloggning används av både administrationen (v1) och mobilappen (v2).
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IServiceManager _services;

    public AuthController(IServiceManager services)
    {
        _services = services;
    }

    /// <summary>
    /// Creates a new account with the role User.
    /// </summary>
    /// <param name="dto">The email, password and name of the new account.</param>
    /// <returns>The account that was created.</returns>
    /// <response code="201">The account was created. You can now log in.</response>
    /// <response code="400">A value is not valid, or the password is too weak.</response>
    /// <response code="409">There is already an account with that email.</response>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
    {
        return StatusCode(StatusCodes.Status201Created, await _services.Auth.RegisterAsync(dto));
    }

    /// <summary>
    /// Logs in and returns a token (JWT).
    /// </summary>
    /// <remarks>
    /// In Swagger: copy the token, click Authorize and paste it there.
    /// </remarks>
    /// <param name="dto">The email address or user name, and the password.</param>
    /// <returns>The token and when it expires.</returns>
    /// <response code="200">The login worked. Returns the token.</response>
    /// <response code="400">The email or the password is missing.</response>
    /// <response code="401">The email, user name or password is wrong.</response>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        return Ok(await _services.Auth.LoginAsync(dto));
    }
}

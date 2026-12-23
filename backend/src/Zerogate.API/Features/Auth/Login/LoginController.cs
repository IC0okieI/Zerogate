using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Core.Settings;

namespace Zerogate.API.Features.Auth.Login;

[ApiController]
[Route("api/auth")]
public class LoginController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<LoginController> _logger;
    private readonly JwtSettings _jwtSettings;

    public LoginController(
        IMediator mediator,
        ILogger<LoginController> logger,
        JwtSettings jwtSettings)
    {
        _mediator = mediator;
        _logger = logger;
        _jwtSettings = jwtSettings;
    }


    [HttpPost("login")]
    [AllowAnonymous]
    [SwaggerOperation(Tags = new[] { "Authentication" })]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] LoginCommand request)
    {
        try
        {
            var result = await _mediator.Send(request);
            if (!result.Success)
            {
                _logger.LogWarning("Login failed for user: {Username}. Error: {Error}", request.Username, result.Error);
                return Result<object>.Failure(DefaultErrors.Unauthorized).ToActionResult();
            }

            Response.Cookies.Append("jwt_access",
                result.Data!.AccessToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
                    Path = "/",
                }
            );

            Response.Cookies.Append("jwt_refresh",
                result.Data!.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays),
                    Path = "/",
                }
            );

            _logger.LogInformation("Login successful for user: {Username}", request.Username);

            return Result<object>.Ok(null).ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during login for user: {Username}", request.Username);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}
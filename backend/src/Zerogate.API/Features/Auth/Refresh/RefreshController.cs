using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Core.Settings;

namespace Zerogate.API.Features.Auth.Refresh;

[ApiController]
[Route("api/auth")]
public class RefreshController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RefreshController> _logger;
    private readonly JwtSettings _jwtSettings;

    public RefreshController(
        IMediator mediator,
        ILogger<RefreshController> logger,
        JwtSettings jwtSettings)
    {
        _mediator = mediator;
        _logger = logger;
        _jwtSettings = jwtSettings;
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [SwaggerOperation(Tags = new[] { "Authentication" })]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Refresh()
    {
        try
        {
            if (!Request.Cookies.TryGetValue("jwt_refresh", out var refreshToken))
            {
                _logger.LogWarning("Refresh failed: jwt_refresh cookie is missing");
                return Result<object>.Failure(DefaultErrors.Unauthorized).ToActionResult();
            }

            var result = await _mediator.Send(new RefreshCommand(refreshToken));
            if (!result.Success)
            {
                _logger.LogWarning("Refresh failed. Error: {Error}", result.Error);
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

            return Result<object>.Ok(null).ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during token refresh");
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

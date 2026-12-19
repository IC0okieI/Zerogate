using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Auth.Status;

[ApiController]
[Route("api/auth")]
public class StatusController : ControllerBase
{
    [HttpGet("status")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Authentication" })]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult Status()
    {
        return Result<object>.Ok(null).ToActionResult();
    }
}

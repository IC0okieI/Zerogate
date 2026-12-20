using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.RescanRootFolder;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class RescanRootFolderController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RescanRootFolderController> _logger;

    public RescanRootFolderController(
        IMediator mediator,
        ILogger<RescanRootFolderController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("root/rescan")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(IEnumerable<AssetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RescanRootFolder([FromRoute] Guid projectId)
    {
        try
        {
            var command = new RescanRootFolderCommand(projectId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while rescanning the root folder.");
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

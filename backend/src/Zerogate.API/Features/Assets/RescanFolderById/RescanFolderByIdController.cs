using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.RescanFolderById;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class RescanFolderByIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RescanFolderByIdController> _logger;

    public RescanFolderByIdController(
        IMediator mediator,
        ILogger<RescanFolderByIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("folder/{folderId:guid}/rescan")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(IEnumerable<AssetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RescanFolderById([FromRoute] Guid projectId, [FromRoute] Guid folderId)
    {
        try
        {
            var command = new RescanFolderByIdCommand(projectId, folderId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while rescanning folder {FolderId}.", folderId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.ListFolderById;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class ListFolderByIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ListFolderByIdController> _logger;

    public ListFolderByIdController(
        IMediator mediator,
        ILogger<ListFolderByIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("folder/{folderId:guid}/list")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(IEnumerable<AssetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ListFolderById([FromRoute] Guid projectId, [FromRoute] Guid folderId)
    {
        try
        {
            var command = new ListFolderByIdCommand(projectId, folderId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while listing folder {FolderId}.", folderId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

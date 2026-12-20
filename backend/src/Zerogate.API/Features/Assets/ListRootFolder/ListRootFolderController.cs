using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.ListRootFolder;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class ListRootFolderController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ListRootFolderController> _logger;

    public ListRootFolderController(
        IMediator mediator,
        ILogger<ListRootFolderController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("root/list")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(IEnumerable<AssetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ListRootFolder([FromRoute] Guid projectId)
    {
        try
        {
            var command = new ListRootFolderCommand(projectId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while listing the root folder.");
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

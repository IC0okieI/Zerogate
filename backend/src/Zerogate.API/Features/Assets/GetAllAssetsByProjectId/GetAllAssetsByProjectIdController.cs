using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.GetAllAssetsByProjectId;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class GetAllAssetsByProjectIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<GetAllAssetsByProjectIdController> _logger;

    public GetAllAssetsByProjectIdController(
        IMediator mediator,
        ILogger<GetAllAssetsByProjectIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(IEnumerable<AssetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAssetsByProjectId([FromRoute] Guid projectId)
    {
        try
        {
            var command = new GetAllAssetsByProjectIdCommand(projectId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while listing all assets for project {ProjectId}.", projectId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

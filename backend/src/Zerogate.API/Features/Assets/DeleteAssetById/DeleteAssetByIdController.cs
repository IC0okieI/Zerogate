using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.DeleteAssetById;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class DeleteAssetByIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<DeleteAssetByIdController> _logger;

    public DeleteAssetByIdController(
        IMediator mediator,
        ILogger<DeleteAssetByIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpDelete("{assetId:guid}")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(AssetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAssetById(
        [FromRoute] Guid projectId,
        [FromRoute] Guid assetId)
    {
        try
        {
            var command = new DeleteAssetByIdCommand(projectId, assetId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting asset {AssetId}.", assetId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

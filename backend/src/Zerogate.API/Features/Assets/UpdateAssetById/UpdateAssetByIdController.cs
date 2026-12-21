using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.UpdateAssetById;

public class UpdateAssetRequest
{
    public string? Name { get; set; }
    public AssetStatus? Status { get; set; }
}

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class UpdateAssetByIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UpdateAssetByIdController> _logger;

    public UpdateAssetByIdController(
        IMediator mediator,
        ILogger<UpdateAssetByIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPut("{assetId:guid}")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(AssetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateAssetById(
        [FromRoute] Guid projectId,
        [FromRoute] Guid assetId,
        [FromBody] UpdateAssetRequest body)
    {
        try
        {
            var command = new UpdateAssetByIdCommand(projectId, assetId, body.Name, body.Status);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating asset {AssetId}.", assetId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

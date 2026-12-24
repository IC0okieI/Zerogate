using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.CreateAsset;

public class CreateAssetRequest
{
    public Guid? ParentFolderId { get; set; }
    public string? Name { get; set; }
    public bool IsFolder { get; set; }
}

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class CreateAssetController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CreateAssetController> _logger;

    public CreateAssetController(
        IMediator mediator,
        ILogger<CreateAssetController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(AssetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsset(
        [FromRoute] Guid projectId,
        [FromBody] CreateAssetRequest body)
    {
        try
        {
            var command = new CreateAssetCommand(projectId, body.ParentFolderId, body.Name ?? string.Empty, body.IsFolder);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating asset {Name}.", body.Name);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

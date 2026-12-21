using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Assets.GetDownloadUrlById;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class GetDownloadUrlByIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<GetDownloadUrlByIdController> _logger;

    public GetDownloadUrlByIdController(
        IMediator mediator,
        ILogger<GetDownloadUrlByIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("{assetId:guid}/download-url")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDownloadUrlById(
        [FromRoute] Guid projectId,
        [FromRoute] Guid assetId)
    {
        try
        {
            var command = new GetDownloadUrlByIdCommand(projectId, assetId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while getting the download URL for asset {AssetId}.", assetId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

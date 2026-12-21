using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Assets.GetUploadUrlByParentIdAndName;

[ApiController]
[Route("api/projects/{projectId}/assets")]
public class GetUploadUrlByParentIdAndNameController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<GetUploadUrlByParentIdAndNameController> _logger;

    public GetUploadUrlByParentIdAndNameController(
        IMediator mediator,
        ILogger<GetUploadUrlByParentIdAndNameController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("upload-url")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Assets" })]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUploadUrlByParentIdAndName(
        [FromRoute] Guid projectId,
        [FromQuery] Guid? parentFolderId,
        [FromQuery] string? name)
    {
        try
        {
            var command = new GetUploadUrlByParentIdAndNameCommand(projectId, parentFolderId, name ?? string.Empty);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while getting the upload URL for asset {Name}.", name);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

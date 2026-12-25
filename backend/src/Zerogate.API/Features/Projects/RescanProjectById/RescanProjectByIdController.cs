using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.RescanProjectById;

[ApiController]
[Route("api/projects")]
public class RescanProjectByIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RescanProjectByIdController> _logger;

    public RescanProjectByIdController(
        IMediator mediator,
        ILogger<RescanProjectByIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("{projectId:guid}/rescan")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(IEnumerable<AssetDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RescanProjectById([FromRoute] Guid projectId)
    {
        try
        {
            var command = new RescanProjectByIdCommand(projectId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while rescanning project {ProjectId}.", projectId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

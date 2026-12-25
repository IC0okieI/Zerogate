using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.CanRescanProjectById;

[ApiController]
[Route("api/projects")]
public class CanRescanProjectByIdController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CanRescanProjectByIdController> _logger;

    public CanRescanProjectByIdController(
        IMediator mediator,
        ILogger<CanRescanProjectByIdController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("permissions/rescan/{projectId:guid}")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CanRescanProjectById([FromRoute] Guid projectId)
    {
        try
        {
            var command = new CanRescanProjectByIdCommand(projectId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while checking permission to rescan project {ProjectId}.", projectId);
            return Result<bool>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.CanEditProject;

[ApiController]
[Route("api/projects")]
public class CanEditProjectController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CanEditProjectController> _logger;

    public CanEditProjectController(
        IMediator mediator,
        ILogger<CanEditProjectController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("permissions/edit/{projectId:guid}")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CanEditProject([FromRoute] Guid projectId)
    {
        try
        {
            var command = new CanEditProjectCommand(projectId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while checking permission to edit project {ProjectId}.", projectId);
            return Result<bool>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

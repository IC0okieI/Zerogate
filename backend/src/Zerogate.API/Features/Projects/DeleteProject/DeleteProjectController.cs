using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.DeleteProject;

[ApiController]
[Route("api/projects")]
public class DeleteProjectController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<DeleteProjectController> _logger;

    public DeleteProjectController(
        IMediator mediator,
        ILogger<DeleteProjectController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpDelete("{projectId:guid}")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteProject([FromRoute] Guid projectId)
    {
        try
        {
            var command = new DeleteProjectCommand(projectId);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting project {ProjectId}.", projectId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

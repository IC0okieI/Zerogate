using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.UpdateProjectName;

public class UpdateProjectNameRequest
{
    public string NewName { get; set; } = string.Empty;
}

[ApiController]
[Route("api/projects")]
public class UpdateProjectNameController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UpdateProjectNameController> _logger;

    public UpdateProjectNameController(
        IMediator mediator,
        ILogger<UpdateProjectNameController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("{projectId:guid}/rename")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateProjectName([FromRoute] Guid projectId, [FromBody] UpdateProjectNameRequest request)
    {
        try
        {
            var command = new UpdateProjectNameCommand(projectId, request.NewName);
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while renaming project {ProjectId}.", projectId);
            return Result<ProjectDto>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

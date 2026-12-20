using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.CreateProject;

[ApiController]
[Route("api/projects")]
public class CreateProjectController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CreateProjectController> _logger;

    public CreateProjectController(
        IMediator mediator,
        ILogger<CreateProjectController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectCommand request)
    {
        try
        {
            var result = await _mediator.Send(request);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating project {ProjectId}.", request.ProjectId);
            return Result<ProjectDto>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

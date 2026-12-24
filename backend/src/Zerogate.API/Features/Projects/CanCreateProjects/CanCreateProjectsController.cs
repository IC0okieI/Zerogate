using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.CanCreateProjects;

[ApiController]
[Route("api/projects")]
public class CanCreateProjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CanCreateProjectsController> _logger;

    public CanCreateProjectsController(
        IMediator mediator,
        ILogger<CanCreateProjectsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("permissions/create")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(Result<CanCreateProjectsResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CanCreateProjects()
    {
        try
        {
            var command = new CanCreateProjectsCommand();
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while checking permission to create projects.");
            return Result<CanCreateProjectsResponseDto>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.GetAllProjects;

[ApiController]
[Route("api/projects")]
public class GetAllProjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<GetAllProjectsController> _logger;

    public GetAllProjectsController(
        IMediator mediator,
        ILogger<GetAllProjectsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(IEnumerable<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllProjects()
    {
        _logger.LogInformation("Received request to get all projects.");

        try
        {
            var command = new GetAllProjectsCommand();
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the request to get all projects.");
            var result = Result<IEnumerable<ProjectDto>>.Failure(DefaultErrors.InternalServerError);
            return result.ToActionResult();
        }
    }
}
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.CreateProjectRoleScoped;

[ApiController]
[Route("api/projects")]
public class CreateProjectRoleScopedController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CreateProjectRoleScopedController> _logger;

    public CreateProjectRoleScopedController(
        IMediator mediator,
        ILogger<CreateProjectRoleScopedController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("role-scoped")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateProjectRoleScoped([FromBody] CreateProjectRoleScopedCommand request)
    {
        try
        {
            var result = await _mediator.Send(request);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating role-scoped project {ProjectName}.", request.Name);
            return Result<ProjectDto>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Perms.GrantFullWorkingAccessToProject;

[ApiController]
[Route("api/perms")]
public class GrantFullWorkingAccessToProjectController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<GrantFullWorkingAccessToProjectController> _logger;

    public GrantFullWorkingAccessToProjectController(
        IMediator mediator,
        ILogger<GrantFullWorkingAccessToProjectController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("projects/{projectId:guid}/fullworking/{userId:guid}")]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Permissions" })]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GrantFullWorkingAccessToProject(Guid projectId, Guid userId)
    {
        try
        {
            var command = new GrantFullWorkingAccessToProjectCommand
            {
                ProjectId = projectId,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while granting full working access on project {ProjectId} to user {UserId}.", projectId, userId);
            return Result<object>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

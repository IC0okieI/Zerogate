using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Users.CreateUser;

[ApiController]
[Route("api/users")]
public class CreateUserController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CreateUserController> _logger;

    public CreateUserController(
        IMediator mediator,
        ILogger<CreateUserController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [Authorize]
    [SwaggerOperation(Tags = new[] { "Users" })]
    [ProducesResponseType(typeof(UserSimpleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand request)
    {
        try
        {
            var result = await _mediator.Send(request);
            return result.ToActionResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating user {Username}.", request.Username);
            return Result<UserSimpleDto>.Failure(DefaultErrors.InternalServerError).ToActionResult();
        }
    }
}

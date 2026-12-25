using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.CanRescanProjectById;

public class CanRescanProjectByIdHandler : IRequestHandler<CanRescanProjectByIdCommand, Result<bool>>
{
    private readonly ILogger<CanRescanProjectByIdHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;

    public CanRescanProjectByIdHandler(
        ILogger<CanRescanProjectByIdHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
    }

    public async ValueTask<Result<bool>> Handle(CanRescanProjectByIdCommand request, CancellationToken cancellationToken)
    {
        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.EditProjects
        );

        return Result<bool>.Ok(hasAccess);
    }
}

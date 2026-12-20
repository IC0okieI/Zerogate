using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.CanCreateProjects;

public class CanCreateProjectsHandler : IRequestHandler<CanCreateProjectsCommand, Result<bool>>
{
    private readonly ILogger<CanCreateProjectsHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;

    public CanCreateProjectsHandler(
        ILogger<CanCreateProjectsHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
    }

    public async ValueTask<Result<bool>> Handle(CanCreateProjectsCommand request, CancellationToken cancellationToken)
    {
        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.CreateProjects
        );

        return Result<bool>.Ok(hasAccess);
    }
}

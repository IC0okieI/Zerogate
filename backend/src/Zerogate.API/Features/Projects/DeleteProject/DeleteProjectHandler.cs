using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.DeleteProject;

public class DeleteProjectHandler : IRequestHandler<DeleteProjectCommand, Result<object>>
{
    private readonly ILogger<DeleteProjectHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IProjectRepository _projectRepository;

    public DeleteProjectHandler(
        ILogger<DeleteProjectHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IProjectRepository projectRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _projectRepository = projectRepository;
    }

    public async ValueTask<Result<object>> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.DeleteProjects
        );
        if (!hasAccess)
        {
            return Result<object>.Failure(DefaultErrors.Forbidden);
        }

        bool deleted = await _projectRepository.DeleteProjectAsync(request.ProjectId);
        if (!deleted)
        {
            return Result<object>.Failure(DefaultErrors.NotFound);
        }

        _logger.LogInformation("Deleted project {ProjectId}.", request.ProjectId);
        return Result<object>.Ok(null);
    }
}

using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.CreateProject;

public class CreateProjectHandler : IRequestHandler<CreateProjectCommand, Result<ProjectDto>>
{
    private readonly ILogger<CreateProjectHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IProjectRepository _projectRepository;

    public CreateProjectHandler(
        ILogger<CreateProjectHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IProjectRepository projectRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _projectRepository = projectRepository;
    }

    public async ValueTask<Result<ProjectDto>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.CreateProjects
        );
        if (!hasAccess)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.Forbidden);
        }

        var projectDto = new ProjectDto
        {
            Id = request.ProjectId,
            Name = request.NameOnDisk,
            NameOnDisk = request.NameOnDisk
        };

        var created = await _projectRepository.CreateProjectAsync(projectDto);
        if (created is null)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.Conflict);
        }

        _logger.LogInformation("Created project {ProjectId}.", created.Id);
        return Result<ProjectDto>.Ok(created);
    }
}

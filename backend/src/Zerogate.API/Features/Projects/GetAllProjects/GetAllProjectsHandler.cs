using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.GetAllProjects;


public class GetAllProjectsHandler : IRequestHandler<GetAllProjectsCommand, Result<IEnumerable<ProjectDto>>>
{
    private readonly ILogger<GetAllProjectsHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IProjectRepository _projectRepository;


    public GetAllProjectsHandler(
        ILogger<GetAllProjectsHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IProjectRepository projectRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _projectRepository = projectRepository;
    }


    public async ValueTask<Result<IEnumerable<ProjectDto>>> Handle(GetAllProjectsCommand request, CancellationToken cancellationToken)
    {
        bool hasAccessToAllProjects = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.ViewProjects
        );
        if (hasAccessToAllProjects)
        {
            var allProjects = await GetAllProjectsAsync();
            return Result<IEnumerable<ProjectDto>>.Ok(allProjects);
        }

        var hasAccessToAnyProject = await _permissionService.HasAnyEntityPermissionAsync(
            _userContext.UserId,
            Permissions.Project.ViewProjects,
            EntityTypeNames.Project
        );
        if (hasAccessToAnyProject)
        {
            var accessibleProjects = await GetAccessibleProjectsAsync();
            return Result<IEnumerable<ProjectDto>>.Ok(accessibleProjects);
        }

        return Result<IEnumerable<ProjectDto>>.Failure(DefaultErrors.Forbidden);
    }

    
    private async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
    {
        IEnumerable<ProjectDto> projects = await _projectRepository.GetAllProjectsAsync();
        return projects;
    }


    private async Task<IEnumerable<ProjectDto>> GetAccessibleProjectsAsync()
    {
        IEnumerable<ProjectDto> projects = await _projectRepository.GetAllProjectsAsync();
        var accessibleProjects = new List<ProjectDto>();

        foreach (var project in projects)
        {
            bool hasAccess = await _permissionService.HasPermissionAsync(
                _userContext.UserId,
                Permissions.Project.ViewProjects,
                project.Id,
                EntityTypeNames.Project
            );

            if (hasAccess)
            {
                accessibleProjects.Add(project);
            }
        }

        return accessibleProjects;
    }
}
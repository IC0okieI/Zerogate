using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.UpdateProjectName;

public class UpdateProjectNameHandler : IRequestHandler<UpdateProjectNameCommand, Result<ProjectDto>>
{
    private readonly ILogger<UpdateProjectNameHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IProjectRepository _projectRepository;

    public UpdateProjectNameHandler(
        ILogger<UpdateProjectNameHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IProjectRepository projectRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _projectRepository = projectRepository;
    }

    public async ValueTask<Result<ProjectDto>> Handle(UpdateProjectNameCommand request, CancellationToken cancellationToken)
    {
        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.EditProjects,
            request.ProjectId,
            EntityTypeNames.Project
        );
        if (!hasAccess)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.Forbidden);
        }

        if (string.IsNullOrWhiteSpace(request.NewName) || request.NewName.Length > 200)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.BadRequest);
        }

        var project = await _projectRepository.GetProjectByIdAsync(request.ProjectId);
        if (project is null)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.NotFound);
        }

        var allProjects = await _projectRepository.GetAllProjectsAsync();
        bool duplicateName = allProjects.Any(p =>
            p.Id != request.ProjectId &&
            string.Equals(p.Name, request.NewName, StringComparison.OrdinalIgnoreCase));
        if (duplicateName)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.Conflict);
        }

        project.Name = request.NewName;

        var updated = await _projectRepository.UpdateProjectAsync(project);
        if (updated is null)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.Conflict);
        }

        _logger.LogInformation("Renamed project {ProjectId} to '{NewName}'.", request.ProjectId, request.NewName);
        return Result<ProjectDto>.Ok(updated);
    }
}

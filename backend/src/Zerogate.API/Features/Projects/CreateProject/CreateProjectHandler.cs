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
    private readonly IWebDavService _webDavService;

    public CreateProjectHandler(
        ILogger<CreateProjectHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IProjectRepository projectRepository,
        IWebDavService webDavService)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _projectRepository = projectRepository;
        _webDavService = webDavService;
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
            Name = request.Name,
            NameOnDisk = request.NameOnDisk
        };

        var created = await _projectRepository.CreateProjectAsync(projectDto);
        if (created is null)
        {
            return Result<ProjectDto>.Failure(DefaultErrors.Conflict);
        }

        // create the directory on the s3 disk
        try
        {
            var createdFolder = await _webDavService.CreateDirectoryAsync("", created.NameOnDisk);
            if (createdFolder is null)
            {
                // remove the project from the database if the directory creation fails
                await _projectRepository.DeleteProjectAsync(created.Id);

                _logger.LogError("Failed to create directory for project {ProjectId}.", created.Id);
                return Result<ProjectDto>.Failure(DefaultErrors.InternalServerError);
            }            
        }
        catch (Exception ex)
        {
            // remove the project from the database if the directory creation fails
            await _projectRepository.DeleteProjectAsync(created.Id);

            _logger.LogError(ex, "An error occurred while creating directory for project {ProjectId}.", created.Id);
            return Result<ProjectDto>.Failure(DefaultErrors.InternalServerError);
        }

        _logger.LogInformation("Created project {ProjectId}.", created.Id);
        return Result<ProjectDto>.Ok(created);
    }
}

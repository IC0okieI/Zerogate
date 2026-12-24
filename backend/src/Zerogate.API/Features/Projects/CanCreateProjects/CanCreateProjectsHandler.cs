using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Projects.CanCreateProjects;

public class CanCreateProjectsHandler : IRequestHandler<CanCreateProjectsCommand, Result<CanCreateProjectsResponseDto>>
{
    private readonly ILogger<CanCreateProjectsHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IUserRepository _userRepository;

    public CanCreateProjectsHandler(
        ILogger<CanCreateProjectsHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IUserRepository userRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _userRepository = userRepository;
    }

    public async ValueTask<Result<CanCreateProjectsResponseDto>> Handle(CanCreateProjectsCommand request, CancellationToken cancellationToken)
    {
        var response = new CanCreateProjectsResponseDto();
        response.Global = false;
        response.HasAnyRoleWithCreateProjectsPermission = false;
        response.RolesWithCreateProjectsPermission = Enumerable.Empty<RoleDto>();

        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.Project.CreateProjects
        );
        if (hasAccess)
        {
            response.Global = hasAccess;
            
            // if the user has global access, he is also capacble to create projects scoped to any roles
            var allRoles = await _userRepository.GetAllRolesAsync();
            response.HasAnyRoleWithCreateProjectsPermission = true;
            response.RolesWithCreateProjectsPermission = allRoles;

            return Result<CanCreateProjectsResponseDto>.Ok(response); // return early
        }


        // check for any role-based CreateProjects permissions
        var user = await _userRepository.GetUserByIdAsync(_userContext.UserId);
        if (user is null)
        {
            _logger.LogWarning("User not found: {UserId}", _userContext.UserId);
            return Result<CanCreateProjectsResponseDto>.Failure(DefaultErrors.NotFound);
        }

        var userRoles = await _userRepository.GetUserRolesAsync(user.Id);
        foreach (var userRole in userRoles)
        {
            bool roleHasAccess = await _permissionService.HasPermissionAsync(
                _userContext.UserId,
                Permissions.Project.CreateProjects,
                userRole.RoleDto.Id,
                EntityTypeNames.Role
            );

            if (roleHasAccess)
            {
                response.HasAnyRoleWithCreateProjectsPermission = true;
                response.RolesWithCreateProjectsPermission = response.RolesWithCreateProjectsPermission.Append(userRole.RoleDto);
            }
        }

        return Result<CanCreateProjectsResponseDto>.Ok(response);
    }
}

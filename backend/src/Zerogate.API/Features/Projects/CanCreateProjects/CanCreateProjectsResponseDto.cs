using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.CanCreateProjects;

public class CanCreateProjectsResponseDto
{
    // Global CreateProjects permission
    public bool Global { get; set; }
    
    // Role-specific CreateProjects permissions
    // used for create projects where everybody with the given role can access the project, assets etc.
    public bool HasAnyRoleWithCreateProjectsPermission { get; set; }
    public IEnumerable<RoleDto> RolesWithCreateProjectsPermission { get; set; } = Enumerable.Empty<RoleDto>();
}
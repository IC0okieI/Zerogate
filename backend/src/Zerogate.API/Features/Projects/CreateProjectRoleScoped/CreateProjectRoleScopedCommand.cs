using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.CreateProjectRoleScoped;

public class CreateProjectRoleScopedCommand : IRequest<Result<ProjectDto>>
{
    public string Name { get; set; } = string.Empty;
    public string NameOnDisk { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
}

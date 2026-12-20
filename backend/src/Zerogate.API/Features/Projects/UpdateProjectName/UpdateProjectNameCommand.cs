using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.UpdateProjectName;

public class UpdateProjectNameCommand : IRequest<Result<ProjectDto>>
{
    public Guid ProjectId { get; set; }
    public string NewName { get; set; } = string.Empty;

    public UpdateProjectNameCommand(Guid projectId, string newName)
    {
        ProjectId = projectId;
        NewName = newName;
    }
}

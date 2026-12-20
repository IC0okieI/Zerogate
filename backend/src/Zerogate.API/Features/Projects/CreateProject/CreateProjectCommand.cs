using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.CreateProject;

public class CreateProjectCommand : IRequest<Result<ProjectDto>>
{
    public Guid ProjectId { get; set; }
    public string NameOnDisk { get; set; } = null!;

    public CreateProjectCommand(Guid projectId, string nameOnDisk)
    {
        ProjectId = projectId;
        NameOnDisk = nameOnDisk;
    }
}

using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.CanEditProject;

public class CanEditProjectCommand : IRequest<Result<bool>>
{
    public Guid ProjectId { get; set; }

    public CanEditProjectCommand(Guid projectId)
    {
        ProjectId = projectId;
    }
}

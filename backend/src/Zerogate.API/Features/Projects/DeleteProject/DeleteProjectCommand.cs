using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.DeleteProject;

public class DeleteProjectCommand : IRequest<Result<object>>
{
    public Guid ProjectId { get; set; }

    public DeleteProjectCommand(Guid projectId)
    {
        ProjectId = projectId;
    }
}

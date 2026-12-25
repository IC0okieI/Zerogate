using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.CanRescanProjectById;

public class CanRescanProjectByIdCommand : IRequest<Result<bool>>
{
    public Guid ProjectId { get; set; }

    public CanRescanProjectByIdCommand(Guid projectId)
    {
        ProjectId = projectId;
    }
}

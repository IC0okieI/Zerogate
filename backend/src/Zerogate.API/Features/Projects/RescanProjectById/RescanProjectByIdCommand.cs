using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.RescanProjectById;

public class RescanProjectByIdCommand : IRequest<Result<IEnumerable<AssetDto>>>
{
    public Guid ProjectId { get; set; }

    public RescanProjectByIdCommand(Guid projectId)
    {
        ProjectId = projectId;
    }
}

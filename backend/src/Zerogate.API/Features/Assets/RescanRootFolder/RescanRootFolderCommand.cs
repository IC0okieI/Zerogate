using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.RescanRootFolder;

public class RescanRootFolderCommand : IRequest<Result<IEnumerable<AssetDto>>>
{
    public Guid ProjectId { get; set; }

    public RescanRootFolderCommand(Guid projectId)
    {
        ProjectId = projectId;
    }
}

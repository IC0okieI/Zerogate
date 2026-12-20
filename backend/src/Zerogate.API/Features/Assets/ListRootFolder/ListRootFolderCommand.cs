using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.ListRootFolder;

public class ListRootFolderCommand : IRequest<Result<IEnumerable<AssetDto>>>
{
    public Guid ProjectId { get; set; }

    public ListRootFolderCommand(Guid projectId)
    {
        ProjectId = projectId;
    }
}

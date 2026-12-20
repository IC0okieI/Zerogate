using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.RescanFolderById;

public class RescanFolderByIdCommand : IRequest<Result<IEnumerable<AssetDto>>>
{
    public Guid ProjectId { get; set; }
    public Guid FolderId { get; set; }

    public RescanFolderByIdCommand(Guid projectId, Guid folderId)
    {
        ProjectId = projectId;
        FolderId = folderId;
    }
}

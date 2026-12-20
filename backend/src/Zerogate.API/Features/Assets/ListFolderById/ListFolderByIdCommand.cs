using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.ListFolderById;

public class ListFolderByIdCommand : IRequest<Result<IEnumerable<AssetDto>>>
{
    public Guid ProjectId { get; set; }
    public Guid FolderId { get; set; }

    public ListFolderByIdCommand(Guid projectId, Guid folderId)
    {
        ProjectId = projectId;
        FolderId = folderId;
    }
}

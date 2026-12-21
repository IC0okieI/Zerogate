using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.CreateAsset;

public class CreateAssetCommand : IRequest<Result<AssetDto>>
{
    public Guid ProjectId { get; set; }
    public Guid? ParentFolderId { get; set; }
    public string Name { get; set; } = string.Empty;

    public CreateAssetCommand(Guid projectId, Guid? parentFolderId, string name)
    {
        ProjectId = projectId;
        ParentFolderId = parentFolderId;
        Name = name;
    }
}

using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.DeleteAssetById;

public class DeleteAssetByIdCommand : IRequest<Result<AssetDto>>
{
    public Guid ProjectId { get; set; }
    public Guid AssetId { get; set; }

    public DeleteAssetByIdCommand(Guid projectId, Guid assetId)
    {
        ProjectId = projectId;
        AssetId = assetId;
    }
}

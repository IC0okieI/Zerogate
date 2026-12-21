using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.UpdateAssetById;

public class UpdateAssetByIdCommand : IRequest<Result<AssetDto>>
{
    public Guid ProjectId { get; set; }
    public Guid AssetId { get; set; }
    public string? Name { get; set; }
    public AssetStatus? Status { get; set; }

    public UpdateAssetByIdCommand(
        Guid projectId,
        Guid assetId,
        string? name,
        AssetStatus? status)
    {
        ProjectId = projectId;
        AssetId = assetId;
        Name = name;
        Status = status;
    }
}

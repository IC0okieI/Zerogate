using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Assets.GetAllAssetsByProjectId;

public class GetAllAssetsByProjectIdCommand : IRequest<Result<IEnumerable<AssetDto>>>
{
    public Guid ProjectId { get; set; }

    public GetAllAssetsByProjectIdCommand(Guid projectId)
    {
        ProjectId = projectId;
    }
}

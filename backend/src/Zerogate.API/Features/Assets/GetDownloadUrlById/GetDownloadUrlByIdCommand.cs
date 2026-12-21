using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Assets.GetDownloadUrlById;

public class GetDownloadUrlByIdCommand : IRequest<Result<string>>
{
    public Guid ProjectId { get; set; }
    public Guid AssetId { get; set; }

    public GetDownloadUrlByIdCommand(Guid projectId, Guid assetId)
    {
        ProjectId = projectId;
        AssetId = assetId;
    }
}

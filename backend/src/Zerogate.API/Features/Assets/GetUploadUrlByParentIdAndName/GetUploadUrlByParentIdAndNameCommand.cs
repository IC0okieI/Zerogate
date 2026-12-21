using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Assets.GetUploadUrlByParentIdAndName;

public class GetUploadUrlByParentIdAndNameCommand : IRequest<Result<string>>
{
    public Guid ProjectId { get; set; }
    public Guid? ParentFolderId { get; set; }
    public string Name { get; set; } = null!;

    public GetUploadUrlByParentIdAndNameCommand(
        Guid projectId,
        Guid? parentFolderId,
        string name)
    {
        ProjectId = projectId;
        ParentFolderId = parentFolderId;
        Name = name;
    }
}

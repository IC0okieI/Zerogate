using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Perms.GrantFullWorkingAccessToProject;

public class GrantFullWorkingAccessToProjectCommand : IRequest<Result<object>>
{
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
}

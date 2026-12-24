using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Projects.CanCreateProjects;

public class CanCreateProjectsCommand : IRequest<Result<CanCreateProjectsResponseDto>>
{
}

using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.GetAllProjects;

public class GetAllProjectsCommand : IRequest<Result<IEnumerable<ProjectDto>>>
{
    // No properties needed for this command as it retrieves all projects without any filters.
}
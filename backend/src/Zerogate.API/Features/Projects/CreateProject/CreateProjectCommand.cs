using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Data.DTOs;

namespace Zerogate.API.Features.Projects.CreateProject;

public class CreateProjectCommand : IRequest<Result<ProjectDto>>
{
    public string Name { get; set; } = string.Empty;
    public string NameOnDisk { get; set; } = string.Empty;

    // public CreateProjectCommand(string name, string nameOnDisk)
    // {
    //     Name = name;
    //     NameOnDisk = nameOnDisk;
    // }
}

using Zerogate.Data.DTOs;

namespace Zerogate.Data.Entities;


public class Project : EntityBase
{
    public string Name { get; set; } = null!;
    public string NameOnDisk { get; set; } = null!;

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();


    public ProjectDto ToDto()
    {
        return new ProjectDto
        {
            Id = Id,
            Name = Name,
            NameOnDisk = NameOnDisk,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt
        };
    }
}


public static class ProjectExtensions
{
    public static IEnumerable<ProjectDto> ToDtos(this IEnumerable<Project> projects)
    {
        return projects.Select(p => p.ToDto());
    }
}
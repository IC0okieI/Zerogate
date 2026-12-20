using Zerogate.Data.DTOs;

namespace Zerogate.Data.Interfaces;

public interface IProjectRepository
{
    // Create
    Task<ProjectDto?> CreateProjectAsync(ProjectDto projectDto);

    // Get
    Task<ProjectDto?> GetProjectByIdAsync(Guid projectId);
    Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();

    // Update
    Task<ProjectDto?> UpdateProjectAsync(ProjectDto projectDto);

    // Delete
    Task<bool> DeleteProjectAsync(Guid projectId);
}
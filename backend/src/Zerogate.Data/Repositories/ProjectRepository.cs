using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Zerogate.Data.DTOs;
using Zerogate.Data.Entities;
using Zerogate.Data.EntityFramework;
using Zerogate.Data.Interfaces;

namespace Zerogate.Data.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProjectRepository> _logger;

    public ProjectRepository(ApplicationDbContext context, ILogger<ProjectRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Create
    public async Task<ProjectDto?> CreateProjectAsync(ProjectDto projectDto)
    {
        // check if a project with the same nameon disk already exists
        var existingProject = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.NameOnDisk == projectDto.NameOnDisk);
        if (existingProject is not null)
        {
            _logger.LogWarning("Project with name on disk '{NameOnDisk}' already exists.", projectDto.NameOnDisk);
            return null;
        }

        var entity = new Project
        {
            Id = projectDto.Id == Guid.Empty ? Guid.NewGuid() : projectDto.Id,
            Name = projectDto.Name,
            NameOnDisk = projectDto.NameOnDisk
        };

        _context.Projects.Add(entity);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created project {ProjectId} with name '{Name}'.", entity.Id, entity.Name);
        return entity.ToDto();
    }

    // Get
    public async Task<ProjectDto?> GetProjectByIdAsync(Guid projectId)
    {
        var project = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == projectId);

        return project?.ToDto();
    }

    public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
    {
        var projects = await _context.Projects
            .AsNoTracking()
            .ToListAsync();

        return projects.Select(p => p.ToDto());
    }

    // Update
    public async Task<ProjectDto?> UpdateProjectAsync(ProjectDto projectDto)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectDto.Id);

        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} was not found for update.", projectDto.Id);
            return null;
        }

        // check if a project with the same nameondisk already exists (excluding the current project)
        var existingProject = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.NameOnDisk == projectDto.NameOnDisk && p.Id != projectDto.Id);
        if (existingProject is not null)
        {
            _logger.LogWarning("Project with name on disk '{NameOnDisk}' already exists.", projectDto.NameOnDisk);
            return null;
        }

        project.Name = projectDto.Name;
        project.NameOnDisk = projectDto.NameOnDisk;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated project {ProjectId}.", project.Id);
        return project.ToDto();
    }

    // Delete
    public async Task<bool> DeleteProjectAsync(Guid projectId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project is null)
        {
            _logger.LogWarning("Project {ProjectId} was not found for delete.", projectId);
            return false;
        }

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted project {ProjectId}.", projectId);
        return true;
    }
}

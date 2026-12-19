namespace Zerogate.Data.Perms;

public class ProjectPermissions
{
    public PermissionType ViewProjects { get; } = new PermissionType("Project.ViewProjects", "View projects");
    public PermissionType EditProjects { get; } = new PermissionType("Project.EditProjects", "Edit projects");
    public PermissionType CreateProjects { get; } = new PermissionType("Project.CreateProjects", "Create projects");
    public PermissionType DeleteProjects { get; } = new PermissionType("Project.DeleteProjects", "Delete projects");

    public PermissionType[] All =>
        [ViewProjects, EditProjects, CreateProjects, DeleteProjects];
}
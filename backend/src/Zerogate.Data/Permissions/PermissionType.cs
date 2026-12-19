namespace Zerogate.Data.Permissions;

/// <summary>
/// Defines a permission by its name and human-readable description.
/// </summary>
public class PermissionType
{
    /// <summary>
    /// Gets the name used to identify the permission during authorization checks.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets a human-readable description of the action the permission allows.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Initializes a permission definition with the specified name and description.
    /// </summary>
    /// <param name="name">The name used to identify the permission during authorization checks.</param>
    /// <param name="description">A human-readable description of the action the permission allows.</param>
    public PermissionType(string name, string description)
    {
        Name = name;
        Description = description;
    }
}

using Zerogate.Data.DTOs;

namespace Zerogate.Data.Entities;

public class Role : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();


    public RoleDto ToDto()
    {
        return new RoleDto
        {
            Id = Id,
            Name = Name,
            Description = Description
        };
    }
}


public static class RoleExtensions
{
    public static IEnumerable<RoleDto> ToDtoList(this IEnumerable<Role> roles)
    {
        return roles.Select(role => role.ToDto());
    }
}
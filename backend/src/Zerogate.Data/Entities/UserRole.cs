using Zerogate.Data.DTOs;

namespace Zerogate.Data.Entities;

public class UserRole : EntityBase
{
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public Guid RoleId { get; set; }
    public virtual Role Role { get; set; } = null!;

    public DateTime AssignedAt { get; set; }


    public UserRoleDto ToDto(UserRole userRole)
    {
        return new UserRoleDto
        {
            Id = userRole.Id,
            UserDto = userRole.User.ToDto(),
            RoleDto = userRole.Role.ToDto(),
            AssignedAt = userRole.AssignedAt
        };
    }
}


public static class UserRoleExtensions
{
    public static IEnumerable<UserRoleDto> ToDtoList(this IEnumerable<UserRole> userRoles)
    {
        return userRoles.Select(ur => ur.ToDto(ur)).ToList();
    }
}

namespace Zerogate.Data.DTOs;

public class UserRoleDto
{
    public Guid Id { get; set; }
    
    public UserDto UserDto { get; set; } = null!;
    public RoleDto RoleDto { get; set; } = null!;

    public DateTime AssignedAt { get; set; }
}
using Zerogate.Data.DTOs;

namespace Zerogate.Data.Entities;

/// <summary>An authentication account.</summary>
public class User : EntityBase
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();


    public UserDto ToDto()
    {
        return new UserDto
        {
            Id = Id,
            Username = Username,
            PasswordHash = PasswordHash,
            PasswordSalt = PasswordSalt,
        };
    }

    public UserSimpleDto ToSimpleDto()
    {
        return new UserSimpleDto
        {
            Id = Id,
            Username = Username,
        };
    }
}

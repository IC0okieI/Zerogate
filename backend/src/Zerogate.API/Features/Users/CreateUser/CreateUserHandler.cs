using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Middleware.Auth;
using Zerogate.Core.Interfaces;
using Zerogate.Core.Services;
using Zerogate.Data.DTOs;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Perms;

namespace Zerogate.API.Features.Users.CreateUser;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<UserSimpleDto>>
{
    private readonly ILogger<CreateUserHandler> _logger;
    private readonly IUserContext _userContext;
    private readonly IPermissionService _permissionService;
    private readonly IUserRepository _userRepository;

    public CreateUserHandler(
        ILogger<CreateUserHandler> logger,
        IUserContext userContext,
        IPermissionService permissionService,
        IUserRepository userRepository)
    {
        _logger = logger;
        _userContext = userContext;
        _permissionService = permissionService;
        _userRepository = userRepository;
    }

    public async ValueTask<Result<UserSimpleDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Result<UserSimpleDto>.Failure(DefaultErrors.BadRequest);
        }

        bool hasAccess = await _permissionService.HasPermissionAsync(
            _userContext.UserId,
            Permissions.User.CreateUserPermission
        );
        if (!hasAccess)
        {
            return Result<UserSimpleDto>.Failure(DefaultErrors.Forbidden);
        }

        JwtHelper.CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

        var created = await _userRepository.CreateUserAsync(
            request.Username,
            Convert.ToBase64String(passwordHash),
            Convert.ToBase64String(passwordSalt));

        if (created is null)
        {
            return Result<UserSimpleDto>.Failure(DefaultErrors.Conflict);
        }

        _logger.LogInformation("Created user {UserId} with username {Username}.", created.Id, created.Username);

        var result = new UserSimpleDto
        {
            Id = created.Id,
            Username = created.Username,
        };

        return Result<UserSimpleDto>.Ok(result);
    }
}

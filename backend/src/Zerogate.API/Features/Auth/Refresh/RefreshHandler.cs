using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Features.Auth.Login;
using Zerogate.Core.Interfaces;

namespace Zerogate.API.Features.Auth.Refresh;

public class RefreshHandler : IRequestHandler<RefreshCommand, Result<TokenContainer>>
{
    private readonly ILogger<RefreshHandler> _logger;
    private readonly IAuthService _authService;
    private readonly IJwtService _jwtService;

    public RefreshHandler(
        ILogger<RefreshHandler> logger,
        IAuthService authService,
        IJwtService jwtService)
    {
        _logger = logger;
        _authService = authService;
        _jwtService = jwtService;
    }

    public async ValueTask<Result<TokenContainer>> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            _logger.LogWarning("Refresh failed: no refresh token");
            return Result<TokenContainer>.Failure(DefaultErrors.Unauthorized);
        }

        if (!_jwtService.ValidateRefreshToken(request.RefreshToken, out var principal))
        {
            _logger.LogWarning("Refresh failed: invalid or expired refresh token");
            return Result<TokenContainer>.Failure(DefaultErrors.Unauthorized);
        }

        if (!Guid.TryParse(principal?.FindFirst("sub")?.Value, out var userId))
        {
            _logger.LogWarning("Refresh failed: invalid subject claim");
            return Result<TokenContainer>.Failure(DefaultErrors.Unauthorized);
        }

        var userDto = await _authService.VerifyUserByIdAsync(userId);
        if (userDto == null)
        {
            _logger.LogWarning("Refresh failed: user {UserId} not found", userId);
            return Result<TokenContainer>.Failure(DefaultErrors.Unauthorized);
        }

        string accessToken = _jwtService.GenerateAccessToken(userDto);
        string refreshToken = _jwtService.GenerateRefreshToken(userDto);

        var container = new TokenContainer(accessToken, refreshToken);

        _logger.LogInformation("Refresh successful for user: {UserId}", userId);
        return Result<TokenContainer>.Ok(container);
    }
}

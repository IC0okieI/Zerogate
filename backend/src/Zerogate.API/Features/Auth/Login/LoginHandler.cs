using Mediator;
using Zerogate.API.Extensions;
using Zerogate.Core.Interfaces;

namespace Zerogate.API.Features.Auth.Login;

public class LoginHandler : IRequestHandler<LoginCommand, Result<TokenContainer>>
{
    private readonly ILogger<LoginHandler> _logger;
    private readonly IAuthService _authService;
    private readonly IJwtService _jwtService;
    
    public LoginHandler(
        ILogger<LoginHandler> logger,
        IAuthService authService,
        IJwtService jwtService)
    {
        _logger = logger;
        _authService = authService;
        _jwtService = jwtService;
    }

    public async ValueTask<Result<TokenContainer>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling login request for user: {Username}", request.Username);

        // verify user
        var userDto = await _authService.VerifyUserAsync(request.Username, request.Password);
        if (userDto == null)
        {
            _logger.LogWarning("User not found or invalid credentials for username: {Username}", request.Username);
            return Result<TokenContainer>.Failure(DefaultErrors.Unauthorized);
        }

        string accessToken = _jwtService.GenerateAccessToken(userDto);
        string refreshToken = _jwtService.GenerateRefreshToken(userDto);

        var container = new TokenContainer(accessToken, refreshToken);

        _logger.LogInformation("Login successful for user: {Username}", request.Username);
        return Result<TokenContainer>.Ok(container);
    }
}
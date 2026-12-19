using Mediator;
using Zerogate.API.Extensions;
using Zerogate.API.Features.Auth.Login;

namespace Zerogate.API.Features.Auth.Refresh;

public class RefreshCommand : IRequest<Result<TokenContainer>>
{
    public string RefreshToken { get; set; } = string.Empty;

    public RefreshCommand(string refreshToken)
    {
        RefreshToken = refreshToken;
    }
}

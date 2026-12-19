using Mediator;
using Zerogate.API.Extensions;

namespace Zerogate.API.Features.Auth.Login;

public class LoginCommand : IRequest<Result<TokenContainer>>
{
    public string Username { get; set; }
    public string Password { get; set; }

    public LoginCommand(string username, string password)
    {
        Username = username;
        Password = password;
    }
}
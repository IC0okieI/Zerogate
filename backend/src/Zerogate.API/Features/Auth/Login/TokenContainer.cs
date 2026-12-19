namespace Zerogate.API.Features.Auth.Login;

public class TokenContainer
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }

    public TokenContainer(string accessToken, string refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }
}
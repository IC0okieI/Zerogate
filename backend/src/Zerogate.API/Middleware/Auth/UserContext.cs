using System.Net;

namespace Zerogate.API.Middleware.Auth;

public class UserContext : IUserContext
{
    public Guid UserId { get; }

    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.Unauthorized;

    public UserContext(IHttpContextAccessor accessor)
    {
        var principal = accessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated == true &&
            Guid.TryParse(principal.FindFirst("sub")?.Value, out var id))
        {
            UserId = id; StatusCode = HttpStatusCode.OK;
        }
    }

    public HttpStatusCode GetStatusCode() => StatusCode;
}

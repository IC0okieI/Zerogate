using System.Net;

namespace Zerogate.API.Middleware.Auth;

public interface IUserContext
{
    Guid UserId { get; }
    HttpStatusCode GetStatusCode();
}

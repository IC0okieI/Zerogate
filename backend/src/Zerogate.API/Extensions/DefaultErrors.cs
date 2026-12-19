namespace Zerogate.API.Extensions;

public static class DefaultErrors
{
    public static readonly Error NotFound = new("NotFound", "The requested resource was not found.");

    public static readonly Error Unauthorized = new("Unauthorized", "The request was not authorized.");

    public static readonly Error BadRequest = new("BadRequest", "The request was invalid or malformed.");
    public static readonly Error Forbidden = new("Forbidden", "You do not have permission to perform this action.");
    public static readonly Error Conflict = new("Conflict", "A conflict occurred with the current state of the resource.");

    public static readonly Error InternalServerError = new("InternalServerError", "An internal server error occurred.");
}

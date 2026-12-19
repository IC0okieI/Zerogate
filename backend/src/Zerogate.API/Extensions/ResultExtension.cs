using Microsoft.AspNetCore.Mvc;

namespace Zerogate.API.Extensions;

/// <summary>
/// Extensions for converting Result to IActionResult
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a Result to an IActionResult
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="result"></param>
    /// <returns></returns>
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.Success)
        {
            return new OkObjectResult(result);
        }

        return result.Error.Code switch
        {
            "NotFound" => new NotFoundObjectResult(result.Error.Description),
            "BadRequest" => new BadRequestObjectResult(result.Error.Description),
            "Unauthorized" => new UnauthorizedObjectResult(result.Error.Description),
            "Forbidden" => new ObjectResult(result.Error.Description) { StatusCode = 403 },
            "Conflict" => new ConflictObjectResult(result.Error.Description),
            _ => new ObjectResult(result.Error.Description) { StatusCode = 500 }
        };
    }
}
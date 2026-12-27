using GamingHubCheckIn.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace GamingHubCheckIn.Api.Mapping;

public static class ErrorMapping
{
    public static ObjectResult ToProblem(this ControllerBase controller, Error error)
    {
        var statusCode = error.Code switch
        {
            var code when code.EndsWith(".NotFound", StringComparison.Ordinal) => StatusCodes.Status404NotFound,
            var code when code.Contains(".Already", StringComparison.Ordinal) => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        return controller.Problem(statusCode: statusCode, title: error.Code, detail: error.Message);
    }
}

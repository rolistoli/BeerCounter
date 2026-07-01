using BeerCounter.Application.Common.Errors;
using BeerCounter.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace BeerCounter.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller,
        Func<T, IActionResult> onSuccess)
    {
        return result.IsSuccess
            ? onSuccess(result.Value)
            : ToProblemResult(controller, result.Error);
    }

    public static IActionResult ToActionResult(
        this Result result,
        ControllerBase controller,
        Func<IActionResult> onSuccess)
    {
        return result.IsSuccess
            ? onSuccess()
            : ToProblemResult(controller, result.Error);
    }

    private static IActionResult ToProblemResult(ControllerBase controller, Error error)
    {
        return error.Type switch
        {
            ErrorType.Validation => CreateProblem(controller, StatusCodes.Status400BadRequest, "Validation error", error),
            ErrorType.Conflict => CreateProblem(controller, StatusCodes.Status409Conflict, "Conflict", error),
            ErrorType.NotFound => CreateProblem(controller, StatusCodes.Status404NotFound, "Not found", error),
            ErrorType.Unauthorized => controller.Unauthorized(),
            _ => CreateProblem(controller, StatusCodes.Status500InternalServerError, "Unexpected error", error)
        };
    }

    private static ObjectResult CreateProblem(
        ControllerBase controller,
        int statusCode,
        string title,
        Error error)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = error.Message,
            Instance = controller.HttpContext.Request.Path
        };

        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };
    }
}

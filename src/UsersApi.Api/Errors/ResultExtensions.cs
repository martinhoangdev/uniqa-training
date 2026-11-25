using Microsoft.AspNetCore.Mvc;
using UsersApi.Core.Common;

namespace UsersApi.Api.Errors;

/// <summary>Maps business results to HTTP responses with problem details (RFC 9457).</summary>
public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this ControllerBase controller,
        Result<T> result,
        Func<T, IActionResult> onSuccess)
    {
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(onSuccess);

        return result.IsSuccess ? onSuccess(result.Value!) : controller.ToProblem(result);
    }

    public static IActionResult ToActionResult(this ControllerBase controller, Result result, Func<IActionResult> onSuccess)
    {
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(onSuccess);

        return result.IsSuccess ? onSuccess() : controller.ToProblem(result);
    }

    private static ActionResult ToProblem(this ControllerBase controller, Result result) => result.Status switch
    {
        ResultStatus.Invalid => controller.ValidationProblem(new ValidationProblemDetails(
            result.Errors.ToDictionary(e => e.Key, e => e.Value))),
        ResultStatus.NotFound => controller.Problem(detail: result.Error, statusCode: StatusCodes.Status404NotFound),
        ResultStatus.Conflict => controller.Problem(detail: result.Error, statusCode: StatusCodes.Status409Conflict),
        _ => throw new InvalidOperationException($"Unexpected result status {result.Status}."),
    };
}

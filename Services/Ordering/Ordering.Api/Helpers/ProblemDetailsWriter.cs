using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Ordering.Application.Common;

namespace Ordering.Api.Helpers;

public static class ProblemDetailsWriter
{
    public static Task WriteAsync(HttpContext context, Error error, CancellationToken cancellationToken)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        var problem = new ProblemDetails
        {
            Title = ReasonPhrases.GetReasonPhrase(statusCode),
            Status = statusCode,
            Detail = error.Description,
            Instance = context.Request.Path
        };
        problem.Extensions["code"] = error.Code;

        return WriteAsync(context, problem, cancellationToken);
    }

    public static Task WriteValidationAsync(
        HttpContext context,
        ValidationException exception,
        CancellationToken cancellationToken)
    {
        var problem = new ProblemDetails
        {
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest,
            Detail = "See the errors extension for validation details.",
            Instance = context.Request.Path
        };
        problem.Extensions["code"] = "Validation.Failed";
        problem.Extensions["errors"] = exception.Errors
            .GroupBy(failure => failure.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).ToArray());

        return WriteAsync(context, problem, cancellationToken);
    }

    private static Task WriteAsync(HttpContext context, ProblemDetails problem, CancellationToken cancellationToken)
    {
        context.Response.StatusCode = problem.Status!.Value;
        return context.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);
    }
}

using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace MyClinic.Api.Helpers;

public static class ErrorOrExtensions
{
    public static IResult ToHttpResult<T>(this ErrorOr<T> result, HttpContext ctx)
    {
        return result.Match(
            value => Results.Ok(value),
            errors => errors.ToProblemHttpResult(ctx)
        );
    }

    public static IResult ToCreated<T>(
        this ErrorOr<T> result,
        HttpContext ctx,
        Func<T, string> uriBuilder
    )
    {
        return result.Match(
            value =>
            {
                var location = uriBuilder(value);
                return Results.Created(location, value);
            },
            errors => errors.ToProblemHttpResult(ctx)
        );
    }

    public static IResult ToNoContent(this ErrorOr<Updated> result, HttpContext ctx)
    {
        return result.Match(
            _ => Results.NoContent(),
            errors => errors.ToProblemHttpResult(ctx)
        );
    }

    public static IResult ToNoContent(this ErrorOr<Deleted> result, HttpContext ctx)
    {
        return result.Match(
            _ => Results.NoContent(),
            errors => errors.ToProblemHttpResult(ctx)
        );
    }
    
    public static IResult ToProblemHttpResult(this List<Error> errors, HttpContext httpContext)
    {
        if (errors.All(e => e.Type == ErrorType.Validation))
        {
            var modelState = new Dictionary<string, string[]>();

            foreach (var group in errors.GroupBy(e => e.Code ?? string.Empty))
            {
                modelState[group.Key] = [.. group.Select(e => e.Description)];
            }

            var vpd = new HttpValidationProblemDetails(modelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed",
                Type = "https://datatracker.ietf.org/doc/html/rfc7807",
                Instance = httpContext.TraceIdentifier
            };

            return Results.ValidationProblem(vpd.Errors, statusCode: vpd.Status);
        }

        var (status, title) = GetStatusAndTitle(errors);
        var pd = new ProblemDetails
        {
            Status = status,
            Title = title,
            Type = "https://datatracker.ietf.org/doc/html/rfc7807",
            Instance = httpContext.TraceIdentifier,
            Detail = errors.Count == 1 ? errors[0].Description : "Multiple errors occurred."
        };

        if (errors.Count > 1)
        {
            pd.Extensions["errors"] = errors.Select(e => new
            {
                code = e.Code,
                description = e.Description,
                type = e.Type.ToString()
            });
        }

        return Results.Problem(pd);
    }

    private static (int status, string title) GetStatusAndTitle(List<Error> errors)
    {
        var primary = errors[0];

        return primary.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation error"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Not found"),
            ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden"),
            ErrorType.Unexpected => (StatusCodes.Status500InternalServerError, "Unexpected error"),
            _ => (StatusCodes.Status400BadRequest, "Bad request")
        };
    }
}
namespace BookStore.Api.Extensions;

public static class ApiResults
{
    // General helper used by the methods below.
    private static IResult CreateProblem(
        string title,
        string message,
        int statusCode)
    {
        return Results.Problem(
            title: title,
            detail: message,
            statusCode: statusCode);
    }

    public static IResult BadRequest(
        string message = "The request is invalid.")
        => CreateProblem(
            "Bad Request",
            message,
            StatusCodes.Status400BadRequest);

    public static IResult Unauthorized(
        string message = "Authentication failed.")
        => CreateProblem(
            "Unauthorized",
            message,
            StatusCodes.Status401Unauthorized);

    public static IResult Forbidden(
        string message = "You do not have permission to access this resource.")
        => CreateProblem(
            "Forbidden",
            message,
            StatusCodes.Status403Forbidden);

    public static IResult NotFound(
        string message = "Resource not found.")
        => CreateProblem(
            "Not Found",
            message,
            StatusCodes.Status404NotFound);

    public static IResult MethodNotAllowed(
        string message = "This HTTP method is not allowed for this resource.")
        => CreateProblem(
            "Method Not Allowed",
            message,
            StatusCodes.Status405MethodNotAllowed);

    public static IResult Conflict(
        string message = "A conflict occurred with the current resource.")
        => CreateProblem(
            "Conflict",
            message,
            StatusCodes.Status409Conflict);

    public static IResult UnsupportedMediaType(
        string message = "The supplied media type is not supported.")
        => CreateProblem(
            "Unsupported Media Type",
            message,
            StatusCodes.Status415UnsupportedMediaType);

    public static IResult UnprocessableEntity(
        string message = "The request could not be processed.")
        => CreateProblem(
            "Unprocessable Entity",
            message,
            StatusCodes.Status422UnprocessableEntity);

    public static IResult TooManyRequests(
        string message = "Too many requests. Please try again later.")
        => CreateProblem(
            "Too Many Requests",
            message,
            StatusCodes.Status429TooManyRequests);

    public static IResult ServiceUnavailable(
        string message = "The service is temporarily unavailable.")
        => CreateProblem(
            "Service Unavailable",
            message,
            StatusCodes.Status503ServiceUnavailable);

    public static IResult GatewayTimeout(
        string message = "The server timed out waiting for a response.")
        => CreateProblem(
            "Gateway Timeout",
            message,
            StatusCodes.Status504GatewayTimeout);
}

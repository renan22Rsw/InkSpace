using InkSpace.Api.Exceptions;

namespace InkSpace.Api.Middlewares;

public class GlobalExceptionMiddleware
{

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {

            if (context.Response.HasStarted)
            {
                throw;
            }


            string message;

            switch (ex)
            {
                case AlreadyExistsException:

                    context.Response.StatusCode = 409;
                    message = ex.Message;
                    _logger.LogWarning("An operation was attempted with data that already exists.");
                    break;

                case NotFoundException:

                    context.Response.StatusCode = 404;
                    message = ex.Message;
                    _logger.LogWarning("User lookup failed because the user does not exist.");
                    break;

                case ValidationException:

                    context.Response.StatusCode = 400;
                    message = ex.Message;
                    _logger.LogWarning("Request validation failed.");
                    break;

                case UnauthorizedAccessException:
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    message = ex.Message;
                    _logger.LogWarning("Unauthorized access attempt.");
                    break;


                default:
                    context.Response.StatusCode = 500;
                    message = "An unexpected error occurred.";
                    _logger.LogError(ex, "An unexpected error occurred while processing the request.");
                    break;
            }

            await context.Response.WriteAsJsonAsync(new
            {
                statusCode = context.Response.StatusCode,
                message

            });


        }
    }

}

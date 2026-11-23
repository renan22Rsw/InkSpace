using InkSpace.Api.Exceptions;

namespace InkSpace.Api.Middlewares;

public class GlobalExceptionMiddleware
{

    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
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
                    break;

                case NotFoundException:

                    context.Response.StatusCode = 404;
                    message = ex.Message;
                    break;

                case ValidationException:

                    context.Response.StatusCode = 400;
                    message = ex.Message;
                    break;

                default:
                    context.Response.StatusCode = 500;
                    message = "An unexpected error occurred.";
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

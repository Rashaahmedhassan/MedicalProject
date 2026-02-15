using System.Net;
using Medical.Application.Common;

namespace Medical.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        ResponseResult<object> response;

        switch (ex)
        {
            case KeyNotFoundException _:
                response = ResponseHandler.NotFound<object>(ex.Message);
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                break;

            case UnauthorizedAccessException _:
                response = ResponseHandler.Unauthorized<object>(ex.Message);
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                break;

            case ArgumentException _:
                response = ResponseHandler.Fail<object>(ex.Message, 400);
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                break;

            case InvalidOperationException _:
                response = ResponseHandler.Fail<object>(ex.Message, 409);
                context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                break;

            default:
                response = ResponseHandler.ServerError<object>(ex.Message);
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                break;
        }

        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(response);
    }
}
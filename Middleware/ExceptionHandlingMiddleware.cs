using System.Net;
using System.Text.Json;
namespace DiscountServiceApi.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next,ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch(ArgumentException ex) { await Write(context,HttpStatusCode.BadRequest,ex.Message); }
        catch(InvalidOperationException ex) { await Write(context,HttpStatusCode.UnprocessableEntity,ex.Message); }
        catch(Exception ex)
        {
            logger.LogError(ex,"Unhandled API exception");
            await Write(context,HttpStatusCode.InternalServerError,"An unexpected error occurred.");
        }
    }
    private static async Task Write(HttpContext context,HttpStatusCode status,string message)
    {
        if(context.Response.HasStarted)return;
        context.Response.Clear(); context.Response.StatusCode=(int)status;
        context.Response.ContentType="application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        { status=(int)status,error=message,traceId=context.TraceIdentifier }));
    }
}

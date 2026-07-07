using System.Net;

namespace WebApplication1.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        public ExceptionHandlerMiddleware(ILogger logger, RequestDelegate requestDelegate)
        {
            Logger = logger;
            RequestDelegate = requestDelegate;
        }

        public ILogger Logger { get; }
        public RequestDelegate RequestDelegate { get; }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await RequestDelegate(httpContext);
            }
            catch(Exception ex)
            {
                var errorId = Guid.NewGuid();
                //log the exception
                Logger.LogError(ex, $"{errorId}: {ex.Message}");
                //return a custom error response
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                var error = new
                {
                    Id = errorId,
                    ErrorMessage = ex.Message,
                };
                await httpContext.Response.WriteAsJsonAsync(error);
            }
        }
    }
}

namespace LibrarySystem.Middlewares
{
    public class ErrorHandlingMiddleware
    {
     private readonly RequestDelegate _next;

       public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

      public async Task Invoke(HttpContext context, ILogger<ErrorHandlingMiddleware> logger)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An unhandled exception occurred while processing the request.");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "אירעה שגיאה פנימית בשרת. נא לנסות שוב מאוחר יותר.",
                    status = 500
                });            }
                        }
      

    }

}
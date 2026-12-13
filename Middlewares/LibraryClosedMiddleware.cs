namespace LibrarySystem.Middlewares
{
    public class LibraryClosedMiddleware
    {
        private readonly RequestDelegate _next;
        public LibraryClosedMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context, IConfiguration config)
        {
            // בדיקה האם המשתנה LibraryClosed מוגדר כ-true בקובץ ההגדרות
            if (config.GetValue<bool>("LibraryClosed"))
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsync("{\"message\": \"הספרייה סגורה כעת. נא לחזור מאוחר יותר.\"}");
                return; // Short-circuit: עצירה מוחלטת, הבקשה לא תגיע לבקר!
            }

            await _next.Invoke(context);
        }

    }
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseLibraryClosed(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LibraryClosedMiddleware>();
        }
         public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
            {
                return builder.UseMiddleware<ErrorHandlingMiddleware>();
            }
}}
namespace PokemonShortLink.API.Middlewares
{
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
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "Business Rule Exception: {Message}", ex.Message);
                await HandleBaseExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                await HandleUnhandledExceptionAsync(context, ex);
            }
        }

        private static async Task HandleBaseExceptionAsync(HttpContext context, BaseException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/json";

            var response = new
            {
                type = "https://tools.ietf.org/html/rfc7807",
                title = ex.Title,
                status = ex.StatusCode,
                detail = ex.Message,
                instance = context.Request.Path.ToString()
            };

            await context.Response.WriteAsJsonAsync(response);
        }

        private static async Task HandleUnhandledExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new
            {
                type = "https://tools.ietf.org/html/rfc7807",
                title = "Internal Server Error",
                status = 500,
                detail = "An unexpected error occurred.",
                instance = context.Request.Path.ToString()
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}

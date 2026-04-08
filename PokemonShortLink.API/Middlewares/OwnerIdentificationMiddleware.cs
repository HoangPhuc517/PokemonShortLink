namespace PokemonShortLink.API.Middlewares
{
    public class OwnerIdentificationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<OwnerIdentificationMiddleware> _logger;
        public OwnerIdentificationMiddleware(RequestDelegate next, ILogger<OwnerIdentificationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            // Ensure middleware only runs for /api/* endpoints
            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                await _next(context);
                return;
            }
            // 1. Read header X-Owner-Id
            var ownerId = context.Request.Headers["X-Owner-Id"].FirstOrDefault();
            // 2. Validate — Null/WhiteSpace → 401
            if (string.IsNullOrWhiteSpace(ownerId))
            {
                _logger.LogWarning("Request to {Path} missing X-Owner-Id header", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    type = "https://tools.ietf.org/html/rfc7807",
                    title = "Unauthorized",
                    status = 401,
                    detail = "X-Owner-Id header is required",
                    instance = context.Request.Path.ToString()
                });
                return;
            }
            // 3. Validate format — longer than 255 or contains invalid chars → 400
            var trimmedOwnerId = ownerId.Trim();
            if (trimmedOwnerId.Length > 255)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    type = "https://tools.ietf.org/html/rfc7807",
                    title = "Bad Request",
                    status = 400,
                    detail = "Owner identifier is too long (max 255 characters)",
                    instance = context.Request.Path.ToString()
                });
                return;
            }
            // 4. Create OwnerContext + collect metadata
            var ownerContext = new OwnerContext
            {
                OwnerId = trimmedOwnerId,
                IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                UserAgent = context.Request.Headers.UserAgent.ToString(),
                Timestamp = DateTime.UtcNow
            };
            
            context.SetOwnerContext(ownerContext);
            _logger.LogInformation("Owner identified: {OwnerId} from {IpAddress}",
                ownerContext.OwnerId, ownerContext.IpAddress);
            
            await _next(context);
        }
    }
}

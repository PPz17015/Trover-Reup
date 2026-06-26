using System.Security.Claims;

namespace TimTroProMaxApplication.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthMiddleware> _logger;

        public AuthMiddleware(RequestDelegate next, ILogger<AuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip authentication for auth pages and static files
            if (IsAuthPage(context.Request.Path) || IsStaticFile(context.Request.Path))
            {
                await _next(context);
                return;
            }

            // Check if user is authenticated via cookie
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                // Redirect to login if not authenticated
                context.Response.Redirect("/Auth/Login?returnUrl=" + Uri.EscapeDataString(context.Request.Path + context.Request.QueryString));
                return;
            }

            // User is authenticated, continue
            await _next(context);
        }

        private static bool IsAuthPage(PathString path)
        {
            return path.StartsWithSegments("/Auth") || 
                   path.StartsWithSegments("/auth") ||
                   path.Value == "/" ||
                   path.Value == "/Index";
        }

        private static bool IsStaticFile(PathString path)
        {
            var pathValue = path.Value.ToLowerInvariant();
            return pathValue.EndsWith(".css") ||
                   pathValue.EndsWith(".js") ||
                   pathValue.EndsWith(".png") ||
                   pathValue.EndsWith(".jpg") ||
                   pathValue.EndsWith(".jpeg") ||
                   pathValue.EndsWith(".gif") ||
                   pathValue.EndsWith(".ico") ||
                   pathValue.EndsWith(".svg");
        }
    }
}

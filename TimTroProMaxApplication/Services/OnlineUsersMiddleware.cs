using System.Security.Claims;
using TimTroProMaxApplication.Services;

namespace TimTroProMaxApplication.Middleware
{
    public class OnlineUsersMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly PathString[] _skipPrefixes = new[]
        {
            new PathString("/css"), new PathString("/js"), new PathString("/images"),
            new PathString("/lib"), new PathString("/_framework"), new PathString("/favicon.ico")
        };
        private const string AnonCookieName = "tpm.anon";

        public OnlineUsersMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, IOnlineUserTracker tracker)
        {
            var path = context.Request.Path;
            if (_skipPrefixes.Any(p => path.StartsWithSegments(p)))
            {
                await _next(context);
                return;
            }

            var key = GetVisitorKey(context);
            tracker.Touch(key, DateTime.UtcNow);

            await _next(context);
        }

        private static string GetVisitorKey(HttpContext ctx)
        {
            if (ctx.User?.Identity?.IsAuthenticated == true)
            {
                var id = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? ctx.User.FindFirst("sub")?.Value;
                if (!string.IsNullOrEmpty(id)) return "u:" + id;
            }

            if (!ctx.Request.Cookies.TryGetValue(AnonCookieName, out var anon)
                || string.IsNullOrWhiteSpace(anon))
            {
                anon = Guid.NewGuid().ToString("N");
                ctx.Response.Cookies.Append(AnonCookieName, anon, new CookieOptions
                {
                    HttpOnly = false,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                });
            }
            return "a:" + anon;
        }
    }
}
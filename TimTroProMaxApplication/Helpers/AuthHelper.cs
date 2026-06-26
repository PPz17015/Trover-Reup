using TimTroProMaxApplication.Models;

namespace TimTroProMaxApplication.Helpers
{
    public static class AuthHelper
    {
        public static UserInfo? GetCurrentUser(HttpContext context)
        {
            return context.Items["CurrentUser"] as UserInfo;
        }

        public static bool IsLoggedIn(HttpContext context)
        {
            return GetCurrentUser(context) != null;
        }

        public static string? GetUserId(HttpContext context)
        {
            var user = GetCurrentUser(context);
            return user?.UserId.ToString();
        }

        public static string? GetUserEmail(HttpContext context)
        {
            var user = GetCurrentUser(context);
            return user?.Email;
        }

        public static string? GetUserName(HttpContext context)
        {
            var user = GetCurrentUser(context);
            return user?.FullName;
        }

        public static string? GetUserRole(HttpContext context)
        {
            var user = GetCurrentUser(context);
            return user?.Role;
        }

        public static bool IsAdmin(HttpContext context)
        {
            var role = GetUserRole(context);
            return role?.ToLower() == "admin";
        }

        public static bool IsUser(HttpContext context)
        {
            var role = GetUserRole(context);
            return role?.ToLower() == "user";
        }
    }
}

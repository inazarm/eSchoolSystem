using Microsoft.AspNetCore.Http;

namespace eSchoolSystem.Services
{
    public class UserSessionHelper
    {
        private const string SessionUserName = "_UserName";
        private const string SessionUserId = "_UserId";

        public static int GetUserId(HttpContext context)
        {
            return context.Session.GetInt32(SessionUserId) ?? 0;
        }

        public static string GetUserName(HttpContext context)
        {
            return context.Session.GetString(SessionUserName);
        }
    }
}

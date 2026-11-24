using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        protected int LoggedInUserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                return claim != null ? int.Parse(claim.Value) : 0;
            }
        }

        protected string LoggedInUserName
        {
            get
            {
                return User.Identity?.Name ?? string.Empty;
            }
        }
    }
}

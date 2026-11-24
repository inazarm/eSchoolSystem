using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace eSchoolSystem.Authorization
{
    public class RolePermissionAuthorizationFilter : IAsyncAuthorizationFilter
    {
        private const int SuperAdminRoleId = 1;
        private readonly SMSDBContext _context;

        public RolePermissionAuthorizationFilter(SMSDBContext context)
        {
            _context = context;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!string.Equals(context.RouteData.Values["area"]?.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
                return;

            if (context.Filters.OfType<IAllowAnonymousFilter>().Any())
                return;

            if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            {
                context.Result = new ChallengeResult("MyCookieAuth");
                return;
            }

            var userIdValue = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var userId))
            {
                context.Result = new ForbidResult("MyCookieAuth");
                return;
            }

            var account = await _context.tbl_User
                .Where(user => user.iUserId == userId && user.isActive && user.tUserStatus)
                .Select(user => new { user.tRoleId })
                .FirstOrDefaultAsync();

            if (account == null || !await _context.tbl_AppRole.AnyAsync(role => role.Id == account.tRoleId && role.IsActive))
            {
                context.Result = new ForbidResult("MyCookieAuth");
                return;
            }

            if (account.tRoleId == SuperAdminRoleId)
                return;

            var controller = context.RouteData.Values["controller"]?.ToString();
            var action = context.RouteData.Values["action"]?.ToString();
            var area = context.RouteData.Values["area"]?.ToString();

            if (string.IsNullOrEmpty(controller) || string.IsNullOrEmpty(action))
            {
                context.Result = new ForbidResult("MyCookieAuth");
                return;
            }

            var controllerMenus = await _context.tbl_AppMenu
                .Where(menu => menu.IsActive && menu.Area == area && menu.Controller == controller)
                .Select(menu => new { menu.Id, menu.Action })
                .ToListAsync();

            var exactMenus = controllerMenus
                .Where(menu => string.Equals(menu.Action, action, StringComparison.OrdinalIgnoreCase))
                .ToList();
            var permissionMenus = exactMenus.Count > 0 ? exactMenus : controllerMenus;
            var menuIds = permissionMenus.Select(menu => menu.Id).ToList();

            if (menuIds.Count == 0)
            {
                context.Result = new ForbidResult("MyCookieAuth");
                return;
            }

            var permissions = await _context.tbl_RolePermission
                .Where(permission => permission.RoleId == account.tRoleId
                    && permission.IsActive
                    && menuIds.Contains(permission.MenuId))
                .Select(permission => new
                {
                    permission.CanView,
                    permission.CanInsert,
                    permission.CanUpdate,
                    permission.CanDelete
                })
                .ToListAsync();

            var allowed = permissions.Any(permission => HasPermission(
                action,
                context.HttpContext.Request.Method,
                permission.CanView,
                permission.CanInsert,
                permission.CanUpdate,
                permission.CanDelete));

            if (!allowed)
                context.Result = new ForbidResult("MyCookieAuth");
        }

        public static bool HasPermission(string action, string httpMethod, bool canView, bool canInsert, bool canUpdate, bool canDelete)
        {
            return GetRequiredOperation(action, httpMethod) switch
            {
                RequiredOperation.View => canView,
                RequiredOperation.Insert => canInsert,
                RequiredOperation.Update => canUpdate,
                RequiredOperation.Delete => canDelete,
                RequiredOperation.InsertOrUpdate => canInsert || canUpdate,
                _ => false
            };
        }

        private static RequiredOperation GetRequiredOperation(string action, string httpMethod)
        {
            if (ContainsAny(action, "Delete", "Remove"))
                return RequiredOperation.Delete;

            if (ContainsAny(action, "Create", "New", "Add", "Promote", "BulkEntry", "EnterStudentResult"))
                return RequiredOperation.Insert;

            if (string.Equals(action, "Save", StringComparison.OrdinalIgnoreCase))
                return RequiredOperation.InsertOrUpdate;

            if (ContainsAny(action, "Edit", "Update", "Toggle", "Publish", "Unpublish", "Lock", "Unlock"))
                return RequiredOperation.Update;

            if (ContainsAny(action, "Get", "Load", "Check", "Search", "Download", "Print", "Details", "Studentlist", "ResultCard", "GrandReport"))
                return RequiredOperation.View;

            if (!string.Equals(httpMethod, "GET", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(httpMethod, "HEAD", StringComparison.OrdinalIgnoreCase))
                return RequiredOperation.Update;

            return RequiredOperation.View;
        }

        private static bool ContainsAny(string value, params string[] fragments)
        {
            return fragments.Any(fragment => value.Contains(fragment, StringComparison.OrdinalIgnoreCase));
        }

        private enum RequiredOperation
        {
            View,
            Insert,
            Update,
            Delete,
            InsertOrUpdate
        }
    }
}

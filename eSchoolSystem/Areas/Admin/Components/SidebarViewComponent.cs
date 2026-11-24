using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Authorization;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Components
{
    public class SidebarViewComponent : ViewComponent
    {
        private const string SidebarViewPath = "~/Areas/Admin/Views/Shared/Components/Sidebar/Default.cshtml";

        private readonly SMSDBContext _context = null;
        public SidebarViewComponent(SMSDBContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync_old()
        {

            //var roleString = HttpContext.Session.GetString("RoleId");
            var roleString = HttpContext.User.FindFirst("RoleId")?.Value;

            if (!int.TryParse(roleString, out int roleId))
                return View(SidebarViewPath, new List<AppMenu>());

            var menuIds = await _context.tbl_RolePermission
                 .Where(r => r.RoleId == roleId && r.CanView && r.IsActive)
                 .Select(r => r.MenuId)
                 .ToListAsync();

            var allMenus = await _context.tbl_AppMenu
                .Where(m => menuIds.Contains(m.Id) ||(m.ParentId != null && menuIds.Contains(m.ParentId.Value)) && m.IsActive)
                .Select(m => new AppMenuModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Controller = m.Controller,
                    Action = m.Action,
                    Area = m.Area,
                    Icon = m.Icon,
                    ParentId = m.ParentId,
                    DisplayOrder = m.DisplayOrder,
                    IsActive = m.IsActive
                })
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();

            return View(allMenus);
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userIdValue = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var userId))
                return View(SidebarViewPath, new List<AppMenuModel>());

            var account = await _context.tbl_User
                .Where(user => user.iUserId == userId && user.isActive && user.tUserStatus)
                .Select(user => new { user.tRoleId })
                .FirstOrDefaultAsync();

            if (account == null || !await _context.tbl_AppRole.AnyAsync(role => role.Id == account.tRoleId && role.IsActive))
                return View(SidebarViewPath, new List<AppMenuModel>());

            var menuQuery = _context.tbl_AppMenu.Where(menu => menu.IsActive);
            if (account.tRoleId != 1)
            {
                var routeMenus = await _context.tbl_AppMenu
                    .Where(menu => menu.IsActive && menu.Controller != null && menu.Action != null)
                    .Select(menu => new { menu.Id, menu.Action })
                    .ToListAsync();
                var permissions = await _context.tbl_RolePermission
                    .Where(permission => permission.RoleId == account.tRoleId && permission.IsActive)
                    .ToDictionaryAsync(permission => permission.MenuId);
                var menuIds = routeMenus
                    .Where(menu => permissions.TryGetValue(menu.Id, out var permission)
                        && RolePermissionAuthorizationFilter.HasPermission(
                            menu.Action,
                            "GET",
                            permission.CanView,
                            permission.CanInsert,
                            permission.CanUpdate,
                            permission.CanDelete))
                    .Select(menu => menu.Id)
                    .ToList();
                var parentIds = await _context.tbl_AppMenu
                    .Where(menu => menuIds.Contains(menu.Id) && menu.ParentId.HasValue)
                    .Select(menu => menu.ParentId.Value)
                    .Distinct()
                    .ToListAsync();

                menuQuery = menuQuery.Where(menu => menuIds.Contains(menu.Id) || parentIds.Contains(menu.Id));
            }

            var allMenus = await menuQuery
                .Select(m => new AppMenuModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Controller = m.Controller,
                    Action = m.Action,
                    Area = m.Area,
                    Icon = m.Icon,
                    ParentId = m.ParentId,
                    DisplayOrder = m.DisplayOrder,
                    IsActive = m.IsActive
                })
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();

            //var financeMenus = allMenus
            //    .Where(menu => menu.Controller == "Voucher"
            //        || menu.Controller == "PostVoucher"
            //        || menu.Controller == "Fees")
            //    .ToList();

            //if (financeMenus.Any())
            //{
            //    var financeParentIds = financeMenus
            //        .Where(menu => menu.ParentId.HasValue)
            //        .Select(menu => menu.ParentId.Value)
            //        .Distinct()
            //        .ToList();
            //    var financeMenu = new AppMenuModel
            //    {
            //        Id = financeMenus.Min(menu => menu.Id),
            //        Name = "Finance",
            //        Controller = "Voucher",
            //        Action = "Index",
            //        Area = "Admin",
            //        Icon = "fa fa-money-bill-wave",
            //        DisplayOrder = financeMenus.Min(menu => menu.DisplayOrder),
            //        IsActive = true
            //    };

            //    allMenus.RemoveAll(menu => financeMenus.Contains(menu));
            //    foreach (var parentId in financeParentIds)
            //    {
            //        if (!allMenus.Any(menu => menu.ParentId == parentId))
            //        {
            //            allMenus.RemoveAll(menu => menu.Id == parentId);
            //        }
            //    }

            //    allMenus.Add(financeMenu);
            //}
            return View(SidebarViewPath, allMenus);
        }
    }
}

using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class PermissionController : BaseController
    {
        private readonly SMSDBContext _context;

        public PermissionController(SMSDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int roleId = 0)
        {
            var model = new PermissionModel();

            var roles = await _context.tbl_AppRole
                .Where(r => r.IsActive && r.Id != 1)
                .OrderBy(r => r.RoleName)
                .ToListAsync();

            ViewBag.Roles = roles;

            if (roleId > 0 && roleId != 1 && roles.Any(role => role.Id == roleId))
            {
                model.RoleId = roleId;

                var menus = await _context.tbl_AppMenu
                    .Where(menu => menu.IsActive && menu.Controller != null && menu.Action != null)
                    .OrderBy(menu => menu.DisplayOrder)
                    .ToListAsync();

                var permissions = await _context.tbl_RolePermission
                    .Where(r => r.RoleId == roleId)
                    .ToListAsync();

                model.Menus = menus.Select(menu =>
                {
                    var permission = permissions
                        .FirstOrDefault(p => p.MenuId == menu.Id);

                    return new MenuPermissionModel
                    {
                        MenuId = menu.Id,
                        MenuName = menu.Name,

                        CanView = permission?.CanView ?? false,
                        CanInsert = permission?.CanInsert ?? false,
                        CanUpdate = permission?.CanUpdate ?? false,
                        CanDelete = permission?.CanDelete ?? false,

                        IsAssigned = permission != null
                    };
                }).ToList();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PermissionModel model)
        {
            if (model.RoleId == 1 || model.Menus == null
                || !await _context.tbl_AppRole.AnyAsync(role => role.Id == model.RoleId && role.IsActive))
                return BadRequest();

            var activeMenuIds = await _context.tbl_AppMenu
                .Where(menu => menu.IsActive && menu.Controller != null && menu.Action != null)
                .Select(menu => menu.Id)
                .ToListAsync();
            var submittedMenuIds = model.Menus.Select(item => item.MenuId).ToList();

            if (submittedMenuIds.Count != submittedMenuIds.Distinct().Count()
                || !activeMenuIds.OrderBy(id => id).SequenceEqual(submittedMenuIds.OrderBy(id => id)))
                return BadRequest("The permission list is invalid or out of date. Reload the page and try again.");

            var existingPermissions = await _context.tbl_RolePermission
                .Where(permission => permission.RoleId == model.RoleId)
                .ToListAsync();

            foreach (var item in model.Menus)
            {
                var permission = existingPermissions.FirstOrDefault(existing => existing.MenuId == item.MenuId);
                if (permission == null)
                {
                    permission = new RolePermission
                    {
                        RoleId = model.RoleId,
                        MenuId = item.MenuId,
                        CreatedBy = LoggedInUserId,
                        CreatedOn = DateTime.UtcNow
                    };
                    _context.tbl_RolePermission.Add(permission);
                }
                else
                {
                    permission.ModifiedBy = LoggedInUserId;
                    permission.ModifiedOn = DateTime.UtcNow;
                }

                permission.CanView = item.CanView;
                permission.CanInsert = item.CanInsert;
                permission.CanUpdate = item.CanUpdate;
                permission.CanDelete = item.CanDelete;
                permission.IsActive = true;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { roleId = model.RoleId });
        }
    }
}

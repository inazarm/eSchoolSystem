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
    public class RoleController : BaseController
    {
        private readonly SMSDBContext _context;
        public RoleController(SMSDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var roles = await _context.tbl_AppRole
                .Select(r => new RoleModel
                {
                    Id = r.Id,
                    RoleName = r.RoleName,
                    RoleDescription = r.RoleDescription,
                    IsActive = r.IsActive
                })
                .ToListAsync();

            return View(roles);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleModel model)
        {
            if (ModelState.IsValid)
            {
                var normalizedRoleName = model.RoleName.Trim();
                if (await _context.tbl_AppRole.AnyAsync(role => role.RoleName == normalizedRoleName))
                {
                    ModelState.AddModelError(nameof(model.RoleName), "A role with this name already exists.");
                    return View(model);
                }

                var role = new AppRole
                {
                    RoleName = normalizedRoleName,
                    RoleDescription = model.RoleDescription,
                    IsActive = true,
                    CreatedBy = LoggedInUserId,
                    CreatedOn = DateTime.UtcNow
                };

                _context.tbl_AppRole.Add(role);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == 1)
                return Forbid();

            var role = await _context.tbl_AppRole.FindAsync(id);

            if (role == null)
                return NotFound();

            var model = new RoleModel
            {
                Id = role.Id,
                RoleName = role.RoleName,
                RoleDescription = role.RoleDescription,
                IsActive = role.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoleModel model)
        {
            if (model.Id == 1)
                return Forbid();

            if (ModelState.IsValid)
            {
                var role = await _context.tbl_AppRole.FindAsync(model.Id);

                if (role == null)
                    return NotFound();

                var normalizedRoleName = model.RoleName.Trim();
                if (await _context.tbl_AppRole.AnyAsync(existing => existing.Id != role.Id && existing.RoleName == normalizedRoleName))
                {
                    ModelState.AddModelError(nameof(model.RoleName), "A role with this name already exists.");
                    return View(model);
                }

                role.RoleName = normalizedRoleName;
                role.RoleDescription = model.RoleDescription;
                role.IsActive = model.IsActive;
                role.ModifiedBy = LoggedInUserId;
                role.ModifiedOn = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 1)
                return Forbid();

            var role = await _context.tbl_AppRole.FindAsync(id);

            if (role == null)
                return NotFound();

            role.IsActive = false;
            role.ModifiedBy = LoggedInUserId;
            role.ModifiedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}

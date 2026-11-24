using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.CustomValidation;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class UserController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        private readonly IWebHostEnvironment _webHostEnvironment = null;
        private readonly UserService _userService = null;
        public UserController(SMSDBContext dBContext, IWebHostEnvironment hostEnvironment, UserService userService)
        {
            _dBContext = dBContext;
            _webHostEnvironment = hostEnvironment;
            _userService = userService;
        }
        public IActionResult Index()
        {
            // Get logged-in user's role from Claims
            int loggedInRoleId = Convert.ToInt32(User.FindFirst("RoleId")?.Value);

            // Base query
            var query = _dBContext.tbl_User
                .Where(u => u.tUserStatus == true);

            // SuperAdmin: hide SuperAdmin users
            if (loggedInRoleId == 1)
            {
                query = query.Where(u => u.tRoleId != 1);
            }

            // Admin: hide SuperAdmin and Admin users
            else if (loggedInRoleId == 2)
            {
                query = query.Where(u => u.tRoleId != 1 && u.tRoleId != 2);
            }

            var users = query
                .Join(_dBContext.tbl_AppRole,
                    user => user.tRoleId,
                    role => role.Id,
                    (user, role) => new { User = user, Role = role })

                .Join(_dBContext.tbl_User,
                    ur => ur.User.CreatedBy,
                    creator => creator.iUserId,
                    (ur, creator) => new
                    {
                        ur.User,
                        ur.Role,
                        Creator = creator
                    })

                .Join(_dBContext.tbl_User,
                    urc => urc.User.ModifiedBy,
                    modifier => modifier.iUserId,
                    (urc, modifier) => new
                    {
                        User = urc.User,
                        Role = urc.Role,
                        Creator = urc.Creator,
                        Modifier = modifier
                    })
                .ToList();

            var userModelList = new List<UserModel>();

            foreach (var user in users)
            {
                userModelList.Add(new UserModel
                {
                    iUserId = user.User.iUserId,
                    tRoleId = user.User.tRoleId,
                    RoleName = user.Role.RoleName,
                    FullName = user.User.FullName,
                    UserName = user.User.UserName,
                    Email = user.User.Email,
                    Password = user.User.Password,
                    ContactNo = user.User.ContactNo,
                    isActive = user.User.isActive,
                    tUserStatus = user.User.tUserStatus,
                    Remarks = user.User.Remarks,
                    CreatedOn = user.User.CreatedOn,
                    CreatedByName = user.Creator.FullName,
                    ModifiedDate = user.User.ModifiedDate,
                    ModifiedName = user.Modifier.FullName
                });
            }

            return View(userModelList);
        }
        public IActionResult Create()
        {
            var model = new UserModel();

            PopulateRoles(model);
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create1(UserModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = new User
                    {
                        tRoleId = model.RoleId,
                        FullName = model.FullName,
                        UserName = model.UserName,
                        Email = model.Email,
                        Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                        ContactNo = model.ContactNo,
                        isActive = true,
                        tUserStatus = true,
                        Remarks = model.Remarks,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = LoggedInUserId,
                        ModifiedBy = LoggedInUserId
                    };

                    _dBContext.tbl_User.Add(user);

                    var appUser = new AppUser
                    {
                        Username = model.UserName,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                        RoleId = model.RoleId,
                        StatusId = 1,
                        Status = "Active",
                        CreatedBy = LoggedInUserId
                    };
                    _dBContext.tbl_AppUser.Add(appUser);
                    await _dBContext.SaveChangesAsync();
                    await AssignDefaultPermissions(model.RoleId);
                    return RedirectToAction(nameof(Index));
                }

                model.Roles = _dBContext.tbl_AppRole
                    .Select(r => new SelectListItem
                    {
                        Value = r.Id.ToString(),
                        Text = r.RoleName
                    }).ToList();
                var errors = ModelState.Values
                   .SelectMany(v => v.Errors)
                   .Select(e => e.ErrorMessage)
                   .ToList();
                TempData["Errors"] = string.Join("|", errors);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = new User
                    {
                        tRoleId = model.RoleId,
                        FullName = model.FullName,
                        UserName = model.UserName,
                        Email = model.Email,
                        Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                        ContactNo = model.ContactNo,
                        isActive = true,
                        tUserStatus = true,
                        Remarks = model.Remarks,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = LoggedInUserId,
                        ModifiedBy = LoggedInUserId
                    };

                    _dBContext.tbl_User.Add(user);

                    var appUser = new AppUser
                    {
                        Username = model.UserName,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                        RoleId = model.RoleId,
                        StatusId = 1,
                        Status = "Active",
                        CreatedBy = LoggedInUserId
                    };

                    _dBContext.tbl_AppUser.Add(appUser);

                    await _dBContext.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                PopulateRoles(model);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                PopulateRoles(model);
                return View(model);
            }
        }
        private async Task AssignDefaultPermissions(int roleId)
        {
            var profileMenus = _dBContext.tbl_AppMenu
                     .Where(m => m.Id == 13 || m.ParentId == 13)
                     .ToList();

            foreach (var menu in profileMenus)
            {
                var permission = new RolePermission
                {
                    RoleId = roleId,
                    MenuId = menu.Id,
                    CanView = true,
                    CanInsert = false,
                    CanUpdate = false,
                    CanDelete = false,
                    IsActive = true,
                    CreatedBy = LoggedInUserId,
                    CreatedOn = DateTime.Now
                };

                _dBContext.tbl_RolePermission.Add(permission);
            }
            await _dBContext.SaveChangesAsync();
        }
        public async Task<IActionResult> Edit1(int id)
        {
            var user = await _dBContext.tbl_User.FirstOrDefaultAsync(m => m.iUserId == id && m.tUserStatus == true);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserModel
            {
                iUserId = user.iUserId,
                tRoleId = user.tRoleId,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                ContactNo = user.ContactNo,
                isActive = user.isActive,
                Remarks = user.Remarks
            };

            return View(model);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _dBContext.tbl_User
                .FirstOrDefaultAsync(m => m.iUserId == id && m.tUserStatus == true);

            if (user == null)
            {
                return NotFound();
            }

            int loggedInRoleId = Convert.ToInt32(User.FindFirst("RoleId")?.Value);

            var model = new UserModel
            {
                iUserId = user.iUserId,
                RoleId = user.tRoleId,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                ContactNo = user.ContactNo,
                isActive = user.isActive,
                Remarks = user.Remarks
            };

            // Role dropdown filtering
            if (loggedInRoleId == 1)
            {
                // SuperAdmin → all except SuperAdmin
                model.Roles = _dBContext.tbl_AppRole
                    .Where(r => r.IsActive && r.Id != 1)
                    .Select(r => new SelectListItem
                    {
                        Value = r.Id.ToString(),
                        Text = r.RoleName
                    }).ToList();
            }
            else if (loggedInRoleId == 2)
            {
                // Admin → all except SuperAdmin + Admin
                model.Roles = _dBContext.tbl_AppRole
                    .Where(r => r.IsActive && r.Id != 1 && r.Id != 2)
                    .Select(r => new SelectListItem
                    {
                        Value = r.Id.ToString(),
                        Text = r.RoleName
                    }).ToList();
            }

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit1(int id, UserModel model)
        {
            if (id != model.iUserId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _dBContext.tbl_User.FirstOrDefaultAsync(m => m.iUserId == id);
                    user.FullName = model.FullName;
                    user.Email = model.Email;
                    user.ContactNo = model.ContactNo;
                    user.isActive = model.isActive;
                    user.Remarks = model.Remarks;
                    user.ModifiedDate = DateTime.UtcNow;
                    user.ModifiedBy = LoggedInUserId;
                    _dBContext.Update(user);
                    await _dBContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(model.iUserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserModel model)
        {
            if (id != model.iUserId)
            {
                return NotFound();
            }
            ModelState.Remove("Password");
            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _dBContext.tbl_User
                        .FirstOrDefaultAsync(m => m.iUserId == id);

                    if (user == null)
                    {
                        return NotFound();
                    }

                    user.tRoleId = model.RoleId;
                    user.FullName = model.FullName;
                    user.UserName = model.UserName;
                    user.Email = model.Email;
                    user.ContactNo = model.ContactNo;
                    user.isActive = model.isActive;
                    user.Remarks = model.Remarks;
                    user.ModifiedDate = DateTime.UtcNow;
                    user.ModifiedBy = LoggedInUserId;

                    _dBContext.Update(user);

                    // Sync AppUser table
                    var appUser = await _dBContext.tbl_AppUser
                        .FirstOrDefaultAsync(a => a.Username == user.UserName);

                    if (appUser != null)
                    {
                        appUser.RoleId = model.RoleId;
                        _dBContext.Update(appUser);
                    }

                    await _dBContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(model.iUserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
        private bool UserExists(int id)
        {
            return _dBContext.tbl_User.Any(e => e.iUserId == id);
        }

        [HttpPost]
        public IActionResult CheckUsernameExists(string username)
        {
            var user = _dBContext.tbl_User.FirstOrDefault(u => u.UserName == username);
            if (user != null)
            {
                ViewData["ErrorMessage"] = "Username already exists";
            }
            else
            {
                ViewData["ErrorMessage"] = "";
            }
            return PartialView("_CheckUsernameExists");
        }

        public IActionResult ChangePassword()
        {
            var user = _dBContext.tbl_User.FirstOrDefault(u => u.iUserId == LoggedInUserId);
            if (user == null)
                return NotFound();
            var model = new ChangePasswordModel
            {
                UserId = user.iUserId,
                UserName = user.UserName,     // add this property in model
                FullName = user.FullName      // optional
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            var user = await _dBContext.tbl_User
                .FirstOrDefaultAsync(u => u.iUserId == LoggedInUserId);
            if (user == null || !user.tUserStatus)
                return Unauthorized();

            if (!ModelState.IsValid)
            {
                model.UserName = user.UserName;
                model.FullName = user.FullName;
                return View(model);
            }

            //Validate current password (MANDATORY now)
            if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.Password))
            {
                ModelState.AddModelError("", "Current password is incorrect");
                model.UserName = user.UserName;
                model.FullName = user.FullName;
                return View(model);
            }

            //Confirm password check
            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match");
                model.UserName = user.UserName;
                model.FullName = user.FullName;
                return View(model);
            }

            //Strong password validation
            if (!Regex.IsMatch(model.NewPassword, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W]).{6,}$"))
            {
                ModelState.AddModelError("", "Password must contain uppercase, lowercase, number and special character");
                model.UserName = user.UserName;
                model.FullName = user.FullName;
                return View(model);
            }
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            //Update password
            user.Password = hashedPassword;
            user.ModifiedBy = LoggedInUserId;
            user.ModifiedDate = DateTime.UtcNow;

            _dBContext.Update(user);

            //Sync AppUser table
            var appUser = await _dBContext.tbl_AppUser
                .FirstOrDefaultAsync(a => a.Username == user.UserName);

            if (appUser != null)
            {
                appUser.PasswordHash = hashedPassword;
                _dBContext.Update(appUser);
            }

            await _dBContext.SaveChangesAsync();
            ViewBag.Success = "Password changed successfully!";
            model.CurrentPassword = "";
            model.NewPassword = "";
            model.ConfirmPassword = "";

            model.UserName = user.UserName;
            model.FullName = user.FullName;
            return View(model);
        }

        private void PopulateUsers(ChangePasswordModel model, int roleId)
        {
            if (roleId == 1) // SuperAdmin → ALL users
            {
                model.Users = _dBContext.tbl_User
                    .Where(u => u.tUserStatus)
                    .Select(u => new SelectListItem
                    {
                        Value = u.iUserId.ToString(),
                        Text = u.FullName
                    }).ToList();
            }
            else if (roleId == 2) // Admin → exclude SuperAdmin
            {
                model.Users = _dBContext.tbl_User
                    .Where(u => u.tUserStatus && u.tRoleId != 1)
                    .Select(u => new SelectListItem
                    {
                        Value = u.iUserId.ToString(),
                        Text = u.FullName
                    }).ToList();
            }
        }

        private void PopulateRoles(UserModel model)
        {
            int loggedInRoleId = Convert.ToInt32(User.FindFirst("RoleId")?.Value);

            if (loggedInRoleId == 1)
            {
                // SuperAdmin → all except SuperAdmin
                model.Roles = _dBContext.tbl_AppRole
                    .Where(r => r.IsActive && r.Id != 1)
                    .Select(r => new SelectListItem
                    {
                        Value = r.Id.ToString(),
                        Text = r.RoleName
                    }).ToList();
            }
            else if (loggedInRoleId == 2)
            {
                // Admin → all except SuperAdmin + Admin
                model.Roles = _dBContext.tbl_AppRole
                    .Where(r => r.IsActive && r.Id != 1 && r.Id != 2)
                    .Select(r => new SelectListItem
                    {
                        Value = r.Id.ToString(),
                        Text = r.RoleName
                    }).ToList();
            }
        }
    }
}

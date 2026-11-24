using eSchoolSystem.Data;
using eSchoolSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace eSchoolSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly SMSDBContext _dBContext = null;
        private readonly IWebHostEnvironment _webHostEnvironment = null;
        public AccountController(SMSDBContext dBContext, IWebHostEnvironment hostEnvironment)
        {
            _dBContext = dBContext;
            _webHostEnvironment = hostEnvironment;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(UserModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user =await _dBContext.tbl_User.FirstOrDefaultAsync(predicate: u => u.UserName == model.UserName && u.isActive);
                    if (user==null)
                    {
                        ModelState.AddModelError("", "Invalid login attempt.");
                        return View(model);
                    }
                    //compare the password in login
                    bool isValid = BCrypt.Net.BCrypt.Verify(model.UserPassword, user.Password);
                    
                    if (isValid)
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.iUserId.ToString()),
                            new Claim(ClaimTypes.Name, user.FullName),
                            new Claim("RoleId", user.tRoleId.ToString()) // userRole

                        };
                        var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
                        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                        await HttpContext.SignInAsync("MyCookieAuth", claimsPrincipal);
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid login attempt.");
                        return View(model);
                    }

                   
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Exception : " + ex.Message);
                    return View(model);
                }

            }
            return View(model);
         
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Index", "Account");
        }
    }
}

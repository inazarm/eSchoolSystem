using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using eSchoolSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class ClassCoursesController : BaseController
    {
        private readonly SMSDBContext _context;
        public ClassCoursesController(SMSDBContext context)
        {
            _context = context;
        }
        // GET: ClassCoursesController
        public async Task<IActionResult> Index()
        {
            var details = await (from clsCrs in _context.tbl_CoursesClass
                                join cls in _context.tbl_ClassLevel on clsCrs.ClassId equals cls.ClassId
                                join crs in _context.tbl_Courses on clsCrs.CourseId equals crs.CourseId
                                where clsCrs.Status == true && clsCrs.IsDeleted == false
                                select new CourseClassAssignModel
                                {
                                    ClassId = clsCrs.ClassId,
                                    CourseId = clsCrs.CourseId,
                                    ClassName = "[ "+cls.ClassNo+" ] "+cls.ClassName,
                                    CourseName = crs.CourseName,
                                    CourseCode= crs.CourseCode,
                                    Status=clsCrs.Status,
                                }).ToListAsync();

            return View(details);

        }

        // GET: ClassCoursesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ClassCoursesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ClassCoursesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CourseClassAssignModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    //Check if a record with the same ClassId and CourseId already exists
                    bool exists = await _context.tbl_CoursesClass.AnyAsync(c => c.CourseId == model.CourseId && c.ClassId == model.ClassId);
                    if (exists)
                    {
                        ModelState.AddModelError("", "A record with the same Class Name and Couse Name already exists.");
                        return View(model);
                    }
                   CoursesClass classCourse = new CoursesClass()
                    {
                        CourseId = model.CourseId,
                        ClassId = model.ClassId,
                        CreatedBy = LoggedInUserId,
                        Status = true,
                        IsDeleted = false
                    };
                    await _context.tbl_CoursesClass.AddAsync(classCourse);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(model);
            }
            catch
            {
                return View();
            }
        }

        // GET: ClassCoursesController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ClassCoursesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ClassCoursesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ClassCoursesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

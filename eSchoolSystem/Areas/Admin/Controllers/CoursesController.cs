using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eSchoolSystem.Data;
using eSchoolSystem.Services;
using eSchoolSystem.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class CoursesController : BaseController
    {
        private readonly SMSDBContext _context;
        public CoursesController(SMSDBContext context)
        {
            _context = context;
        }

        // GET: Admin/Courses
        public async Task<IActionResult> Index()
        {
              return View(await _context.tbl_Courses.Where(c=>c.IsDeleted==false).ToListAsync());
        }

        // GET: Admin/Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.tbl_Courses == null)
            {
                return NotFound();
            }

            var course = await _context.tbl_Courses
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("courseCode,courseName,courseDecscription")] CourseModel model)
        {
            if (ModelState.IsValid)
            {
				bool isDuplicate = await _context.tbl_Courses.AnyAsync(c => c.CourseCode == model.courseCode);
				if (isDuplicate)
				{
					ModelState.AddModelError("courseCode", "Course with this code already exists.");
					return View(model);
				}
				Course course = new Course()
                {
                    CourseCode=model.courseCode,
                    CourseName=model.courseName,
                    CourseDecscription=model.courseDecscription,
                    ModifiedBy = LoggedInUserId
                };
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.tbl_Courses == null)
            {
                return NotFound();
            }

            var course = await _context.tbl_Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }

        // POST: Admin/Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("iCourseId,courseCode,courseName,courseDecscription,courseStatus")] Course course)
        {
            if (id != course.CourseId)
            {
                return NotFound();
            }
            if (await _context.tbl_Courses.AnyAsync(c => c.CourseCode == course.CourseCode && c.CourseId != course.CourseId))
            {
                ModelState.AddModelError("courseCode", "Course code already exists.");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    course.ModifiedOn = DateTime.Now;
                    course.ModifiedBy = UserSessionHelper.GetUserId(HttpContext);
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.CourseId))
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
            return View(course);
        }

        // GET: Admin/Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.tbl_Courses == null)
            {
                return NotFound();
            }

            var course = await _context.tbl_Courses
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Admin/Courses/Delete/5
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.tbl_Courses == null)
            {
                return Problem("Entity set 'Course'  is null.");
            }
            var course = await _context.tbl_Courses.FindAsync(id);
            if (course != null)
            {
                course.IsDeleted= true;
                course.ModifiedOn= DateTime.Now;
                course.ModifiedBy = UserSessionHelper.GetUserId(HttpContext);
                _context.Update(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
          return _context.tbl_Courses.Any(e => e.CourseId == id);
        }
    }
}

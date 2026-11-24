using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class GradeSetupController : BaseController
    {
        private readonly SMSDBContext _context;
        public GradeSetupController(SMSDBContext context) { _context = context; }

        public IActionResult Index()
        {
            var vm = new GradeSetupIndexVM { Grades = _context.Set<GradeSetup>().OrderByDescending(x => x.MinPercentage).ToList() };
            return View(vm);
        }

        public IActionResult Create() => View("CreateEdit", new GradeSetup { IsActive = true });

        public IActionResult Edit(int id)
        {
            var model = _context.Set<GradeSetup>().Find(id);
            if (model == null) return NotFound();
            return View("CreateEdit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(GradeSetup model)
        {
            ValidateGrade(model);
            if (!ModelState.IsValid) return View("CreateEdit", model);

            if (model.GradeSetupId == 0) _context.Set<GradeSetup>().Add(model);
            else _context.Set<GradeSetup>().Update(model);

            await _context.SaveChangesAsync();
            TempData["Success"] = "Grade setup saved successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var grade = await _context.Set<GradeSetup>().FindAsync(id);
            if (grade == null) return NotFound();
            grade.IsActive = !grade.IsActive;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Grade status updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        private void ValidateGrade(GradeSetup model)
        {
            if (string.IsNullOrWhiteSpace(model.GradeName)) ModelState.AddModelError(nameof(model.GradeName), "Grade name is required.");
            if (model.MinPercentage < 0 || model.MaxPercentage > 100 || model.MinPercentage > model.MaxPercentage)
                ModelState.AddModelError("", "Percentage range must be between 0 and 100, and Min must be less than or equal to Max.");

            var overlap = _context.Set<GradeSetup>().Any(x => x.GradeSetupId != model.GradeSetupId && x.IsActive && model.IsActive && model.MinPercentage <= x.MaxPercentage && model.MaxPercentage >= x.MinPercentage);
            if (overlap) ModelState.AddModelError("", "This percentage range overlaps with another active grade range.");
        }
    }
}

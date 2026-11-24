using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class ExamScheduleController : BaseController
    {
        private readonly SMSDBContext _context;

        public ExamScheduleController(SMSDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var schedules = await (from schedule in _context.tbl_ScheduleExam
                                   join exam in _context.tbl_Exam on schedule.ExamId equals exam.ExamId
                                   join classLevel in _context.tbl_ClassLevel on schedule.ClassId equals classLevel.ClassId
                                   join academicYear in _context.tbl_AcademicYear on schedule.AcademicYearId equals academicYear.AcademicYearId
                                   where !schedule.IsDeleted
                                   orderby schedule.ExamStartDate descending, schedule.ScheduleExamId descending
                                   select new ExamScheduleListViewModel
                                   {
                                       ScheduleExamId = schedule.ScheduleExamId,
                                       ExamId = schedule.ExamId,
                                       ExamName = exam.ExamName,
                                       ClassName = classLevel.ClassName,
                                       AcademicYear = academicYear.YearName,
                                       StartDate = schedule.ExamStartDate,
                                       EndDate = schedule.ExamEndDate,
                                       IsPublished = schedule.IsPublished,
                                       IsActive = schedule.IsActive
                                   }).ToListAsync();

            return View(schedules);
        }

        public async Task<IActionResult> Create()
        {
            var academicYear = await _context.tbl_AcademicYear
                .Where(year => year.IsActive)
                .OrderByDescending(year => year.AcademicYearId)
                .FirstOrDefaultAsync();

            var startDate = academicYear != null &&
                (DateTime.Today < academicYear.StartDate.Date || DateTime.Today > academicYear.EndDate.Date)
                    ? academicYear.StartDate.Date
                    : DateTime.Today;

            var model = new ScheduleExamViewModel
            {
                AcademicYearId = academicYear?.AcademicYearId ?? 0,
                ExamStartDate = startDate,
                ExamEndDate = startDate,
                IsActive = true
            };

            LoadDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ScheduleExamViewModel model)
        {
            await ValidateScheduleAsync(model);
            if (!ModelState.IsValid)
            {
                LoadDropdowns(model);
                return View(model);
            }

            var schedule = new ScheduleExam
            {
                ExamId = model.ExamId,
                ClassId = model.ClassId,
                AcademicYearId = model.AcademicYearId,
                ExamStartDate = model.ExamStartDate.Date,
                ExamEndDate = model.ExamEndDate.Date,
                IsPublished = false,
                IsActive = true,
                IsDeleted = false,
                CreatedOn = DateTime.Now,
                CreatedBy = LoggedInUserId
            };

            _context.tbl_ScheduleExam.Add(schedule);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Exam scheduled successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var schedule = await _context.tbl_ScheduleExam
                .FirstOrDefaultAsync(item => item.ScheduleExamId == id && !item.IsDeleted);

            if (schedule == null)
            {
                return NotFound();
            }

            if (schedule.IsPublished)
            {
                TempData["Error"] = "Closed exam schedules cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            var model = new ScheduleExamViewModel
            {
                ScheduleExamId = schedule.ScheduleExamId,
                ExamId = schedule.ExamId,
                ClassId = schedule.ClassId,
                AcademicYearId = schedule.AcademicYearId,
                ExamStartDate = schedule.ExamStartDate,
                ExamEndDate = schedule.ExamEndDate,
                IsPublished = schedule.IsPublished,
                IsActive = schedule.IsActive
            };

            LoadDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ScheduleExamViewModel model)
        {
            if (id != model.ScheduleExamId)
            {
                return NotFound();
            }

            var schedule = await _context.tbl_ScheduleExam
                .FirstOrDefaultAsync(item => item.ScheduleExamId == id && !item.IsDeleted);

            if (schedule == null)
            {
                return NotFound();
            }

            if (schedule.IsPublished)
            {
                TempData["Error"] = "Closed exam schedules cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            await ValidateScheduleAsync(model, id);
            if (!ModelState.IsValid)
            {
                LoadDropdowns(model);
                return View(model);
            }

            schedule.ExamId = model.ExamId;
            schedule.ClassId = model.ClassId;
            schedule.AcademicYearId = model.AcademicYearId;
            schedule.ExamStartDate = model.ExamStartDate.Date;
            schedule.ExamEndDate = model.ExamEndDate.Date;
            schedule.IsActive = model.IsActive;
            schedule.IsPublished = model.IsPublished;
            schedule.ModifiedOn = DateTime.Now;
            schedule.ModifiedBy = LoggedInUserId;

            await _context.SaveChangesAsync();

            TempData["Success"] = model.IsPublished
                ? "Exam schedule closed successfully."
                : "Exam schedule updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateScheduleAsync(ScheduleExamViewModel model, int? excludedScheduleId = null)
        {
            if (model.ExamId <= 0)
            {
                ModelState.AddModelError(nameof(model.ExamId), "Select an exam.");
            }
            else if (!await _context.tbl_Exam.AnyAsync(exam =>
                         exam.ExamId == model.ExamId && exam.IsActive && !exam.IsDeleted))
            {
                ModelState.AddModelError(nameof(model.ExamId), "Select an active exam.");
            }

            if (model.ClassId <= 0)
            {
                ModelState.AddModelError(nameof(model.ClassId), "Select a class.");
            }
            else if (!await _context.tbl_ClassLevel.AnyAsync(classLevel =>
                         classLevel.ClassId == model.ClassId && classLevel.ClassStatus))
            {
                ModelState.AddModelError(nameof(model.ClassId), "Select an active class.");
            }

            var academicYear = model.AcademicYearId > 0
                ? await _context.tbl_AcademicYear.FirstOrDefaultAsync(year =>
                    year.AcademicYearId == model.AcademicYearId && year.IsActive)
                : null;

            if (academicYear == null)
            {
                ModelState.AddModelError(nameof(model.AcademicYearId), "Select an active academic year.");
            }

            if (model.ExamStartDate.Date > model.ExamEndDate.Date)
            {
                ModelState.AddModelError(nameof(model.ExamEndDate), "End date must be on or after the start date.");
            }

            if (academicYear != null &&
                (model.ExamStartDate.Date < academicYear.StartDate.Date ||
                 model.ExamEndDate.Date > academicYear.EndDate.Date))
            {
                ModelState.AddModelError(string.Empty,
                    $"Exam dates must fall within the academic year ({academicYear.StartDate:dd-MMM-yyyy} to {academicYear.EndDate:dd-MMM-yyyy}).");
            }

            if (model.ExamId > 0 && model.ClassId > 0 && model.AcademicYearId > 0)
            {
                var duplicate = await _context.tbl_ScheduleExam.AnyAsync(schedule =>
                    schedule.ScheduleExamId != excludedScheduleId &&
                    schedule.ExamId == model.ExamId &&
                    schedule.ClassId == model.ClassId &&
                    schedule.AcademicYearId == model.AcademicYearId &&
                    !schedule.IsDeleted);

                if (duplicate)
                {
                    ModelState.AddModelError(string.Empty,
                        "This exam is already scheduled for the selected class and academic year.");
                }

                var dateConflict = await _context.tbl_ScheduleExam.AnyAsync(schedule =>
                    schedule.ScheduleExamId != excludedScheduleId &&
                    schedule.ClassId == model.ClassId &&
                    schedule.AcademicYearId == model.AcademicYearId &&
                    schedule.IsActive && !schedule.IsDeleted &&
                    model.ExamStartDate.Date <= schedule.ExamEndDate &&
                    model.ExamEndDate.Date >= schedule.ExamStartDate);

                if (dateConflict)
                {
                    ModelState.AddModelError(string.Empty,
                        "These dates overlap another active exam schedule for the selected class and academic year.");
                }
            }
        }

        private void LoadDropdowns(ScheduleExamViewModel model)
        {
            model.Exams = _context.tbl_Exam
                .Where(exam => exam.IsActive && !exam.IsDeleted)
                .OrderBy(exam => exam.ExamName)
                .Select(exam => new SelectListItem
                {
                    Value = exam.ExamId.ToString(),
                    Text = exam.ExamName
                }).ToList();

            model.Classes = _context.tbl_ClassLevel
                .Where(classLevel => classLevel.ClassStatus)
                .OrderBy(classLevel => classLevel.ClassNo)
                .Select(classLevel => new SelectListItem
                {
                    Value = classLevel.ClassId.ToString(),
                    Text = classLevel.ClassName
                }).ToList();

            model.AcademicYears = _context.tbl_AcademicYear
                .Where(year => year.IsActive)
                .OrderByDescending(year => year.AcademicYearId)
                .Select(year => new SelectListItem
                {
                    Value = year.AcademicYearId.ToString(),
                    Text = year.YearName
                }).ToList();
        }
    }
}

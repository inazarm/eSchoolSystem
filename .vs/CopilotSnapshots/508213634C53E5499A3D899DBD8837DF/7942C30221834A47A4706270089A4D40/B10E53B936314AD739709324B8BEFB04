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
    public class ExamController : Controller
    {
        private readonly SMSDBContext _context;

        public ExamController(SMSDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var exams = await _context.tbl_Exam
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.ExamId)
                .Select(x => new ExamListViewModel
                {
                    ExamId = x.ExamId,
                    ExamName = x.ExamName,
                    Description = x.Description,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return View(exams);
        }

        public IActionResult Create()
        {
            return View(new ExamViewModel
            {
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExamViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            bool exists = await _context.tbl_Exam.AnyAsync(x =>
                x.ExamName.ToLower() == vm.ExamName.Trim().ToLower()
                && !x.IsDeleted);

            if (exists)
            {
                ModelState.AddModelError(nameof(vm.ExamName), "This exam already exists.");
                return View(vm);
            }

            var exam = new Exam
            {
                ExamName = vm.ExamName.Trim(),
                Description = vm.Description,
                IsActive = vm.IsActive,
                IsDeleted = false,
                CreatedOn = DateTime.Now,
                CreatedBy = 1
            };

            _context.tbl_Exam.Add(exam);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Exam created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditExam(int id)
        {
            var exam = await _context.tbl_Exam
                .Where(x => x.ExamId == id && !x.IsDeleted)
                .Select(x => new ExamViewModel
                {
                    ExamId = x.ExamId,
                    ExamName = x.ExamName,
                    Description = x.Description,
                    IsActive = x.IsActive
                })
                .FirstOrDefaultAsync();

            if (exam == null)
                return NotFound();

            return View(exam);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditExam(int id, ExamViewModel vm)
        {
            if (id != vm.ExamId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(vm);

            bool exists = await _context.tbl_Exam.AnyAsync(x =>
                x.ExamId != vm.ExamId &&
                x.ExamName.ToLower() == vm.ExamName.Trim().ToLower()
                && !x.IsDeleted);

            if (exists)
            {
                ModelState.AddModelError(nameof(vm.ExamName), "This exam already exists.");
                return View(vm);
            }

            var exam = await _context.tbl_Exam
                .FirstOrDefaultAsync(x => x.ExamId == id && !x.IsDeleted);

            if (exam == null)
                return NotFound();

            exam.ExamName = vm.ExamName.Trim();
            exam.Description = vm.Description;
            exam.IsActive = vm.IsActive;
            exam.ModifiedOn = DateTime.Now;
            exam.ModifiedBy = 1;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Exam updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExam(int id)
        {
            var exam = await _context.tbl_Exam
                .FirstOrDefaultAsync(x => x.ExamId == id && !x.IsDeleted);

            if (exam == null)
                return NotFound();

            bool isScheduled = await _context.tbl_ScheduleExam
                .AnyAsync(x => x.ExamId == id && !x.IsDeleted);

            if (isScheduled)
            {
                TempData["Error"] = "This exam cannot be deleted because it is already scheduled.";
                return RedirectToAction(nameof(Index));
            }

            exam.IsDeleted = true;
            exam.IsActive = false;
            exam.ModifiedOn = DateTime.Now;
            exam.ModifiedBy = 1;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Exam deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        // =========================
        // SCHEDULE EXAM
        // =========================

        public IActionResult Schedules()
        {
            return RedirectToAction("Index", "ExamSchedule", new { area = "Admin" });
        }

        public IActionResult Scheduling()
        {
            return RedirectToAction("Create", "ExamSchedule", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Scheduling(ScheduleExamViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns(vm);
                return View(vm);
            }

            var academicYear = await _context.tbl_AcademicYear
                .FirstOrDefaultAsync(a => a.AcademicYearId == vm.AcademicYearId && a.IsActive);

            if (academicYear == null)
            {
                ModelState.AddModelError("", "Invalid academic year.");
                LoadDropdowns(vm);
                return View(vm);
            }

            if (vm.ExamStartDate > vm.ExamEndDate)
            {
                ModelState.AddModelError("", "Start date cannot be greater than end date.");
                LoadDropdowns(vm);
                return View(vm);
            }

            if (vm.ExamStartDate < academicYear.StartDate || vm.ExamEndDate > academicYear.EndDate)
            {
                ModelState.AddModelError("", $"Exam dates must be between {academicYear.StartDate:dd-MMM-yyyy} and {academicYear.EndDate:dd-MMM-yyyy}.");
                LoadDropdowns(vm);
                return View(vm);
            }

            bool alreadyScheduled = await _context.tbl_ScheduleExam.AnyAsync(x =>
                x.ExamId == vm.ExamId &&
                x.ClassId == vm.ClassId &&
                x.AcademicYearId == vm.AcademicYearId &&
                !x.IsDeleted);

            if (alreadyScheduled)
            {
                ModelState.AddModelError("", "This exam is already scheduled for selected class and academic year.");
                LoadDropdowns(vm);
                return View(vm);
            }

            var schedule = new ScheduleExam
            {
                ExamId = vm.ExamId,
                ClassId = vm.ClassId,
                AcademicYearId = vm.AcademicYearId,
                ExamStartDate = vm.ExamStartDate,
                ExamEndDate = vm.ExamEndDate,
                IsPublished = false,
                IsActive = true,
                IsDeleted = false,
                CreatedOn = DateTime.Now,
                CreatedBy = 1
            };

            _context.tbl_ScheduleExam.Add(schedule);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Exam scheduled successfully.";
            return RedirectToAction("Index", "ExamSchedule", new { area = "Admin" });
        }

        public IActionResult Edit(int id)
        {
            return RedirectToAction("Edit", "ExamSchedule", new { area = "Admin", id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ScheduleExamViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns(vm);
                return View(vm);
            }

            var schedule = await _context.tbl_ScheduleExam
                .FirstOrDefaultAsync(x => x.ScheduleExamId == id && !x.IsDeleted);

            if (schedule == null)
                return NotFound();

            if (schedule.IsPublished)
            {
                TempData["Error"] = "Closed exams cannot be edited.";
                return RedirectToAction(nameof(Schedules));
            }

            if (vm.ExamEndDate < schedule.ExamStartDate)
            {
                ModelState.AddModelError("", "End date cannot be less than start date.");
                LoadDropdowns(vm);
                return View(vm);
            }

            schedule.ExamEndDate = vm.ExamEndDate;
            schedule.IsPublished = vm.IsPublished;
            schedule.ModifiedOn = DateTime.Now;
            schedule.ModifiedBy = 1;

            await _context.SaveChangesAsync();

            TempData["Success"] = vm.IsPublished
                ? "Exam closed successfully."
                : "Exam schedule updated successfully.";

            return RedirectToAction("Index", "ExamSchedule", new { area = "Admin" });
        }

        private void LoadDropdowns(ScheduleExamViewModel vm)
        {
            vm.Exams = _context.tbl_Exam
                .Where(e => e.IsActive && !e.IsDeleted)
                .OrderBy(e => e.ExamName)
                .Select(e => new SelectListItem
                {
                    Value = e.ExamId.ToString(),
                    Text = e.ExamName
                }).ToList();

            vm.Classes = _context.tbl_ClassLevel
                .Where(c => c.ClassStatus)
                .OrderBy(c => c.ClassNo)
                .Select(c => new SelectListItem
                {
                    Value = c.ClassId.ToString(),
                    Text = c.ClassName
                }).ToList();

            vm.AcademicYears = _context.tbl_AcademicYear
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.AcademicYearId)
                .Select(a => new SelectListItem
                {
                    Value = a.AcademicYearId.ToString(),
                    Text = a.YearName
                }).ToList();
        }
    }
}
#region
//using eSchoolSystem.Areas.Admin.Models;
//using eSchoolSystem.Data;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Linq;
//using System.Threading.Tasks;

//namespace eSchoolSystem.Areas.Admin.Controllers
//{
//    [Authorize]
//    [Area("Admin")]
//    public class ExamController : Controller
//    {
//        private readonly SMSDBContext _context;
//        public ExamController(SMSDBContext context)
//        {
//            _context = context;
//        }

//        // GET: ExamController
//        public async Task<IActionResult> Index()
//        {
//            var exams = await _context.tbl_Exam
//               .Where(x => !x.IsDeleted)
//               .OrderByDescending(x => x.ExamId)
//               .ToListAsync();
//            return View(exams);
//        }

//        // GET: ExamController/Details/5
//        public ActionResult Details(int id)
//        {
//            return View();
//        }

//        // GET: Create Exam
//        public IActionResult Create()
//        {
//            var vm = new ScheduleExamViewModel
//            {
//                ExamStartDate = DateTime.Today,
//                ExamEndDate = DateTime.Today.AddMonths(1),
//                Exams = _context.tbl_Exam
//                    .Where(x => x.IsActive)
//                    .Select(e => new SelectListItem
//                    {
//                        Value = e.ExamId.ToString(),
//                        Text = e.ExamName
//                    }).ToList(),
//                Classes = _context.tbl_ClassLevel
//                    .Select(c => new SelectListItem
//                    {
//                        Value = c.ClassId.ToString(),
//                        Text = c.ClassName
//                    }).ToList(),
//                AcademicYears = _context.tbl_AcademicYear
//                .Select(a => new SelectListItem
//                {
//                    Value = a.AcademicYearId.ToString(),
//                    Text = a.YearName
//                }).ToList(),
//                IsActive = true
//            };
//            return View(vm);
//        }

//        // POST: Create Exam
//        [HttpPost]
//        public async Task<IActionResult> Create(ScheduleExamViewModel vm)
//        {
//            if (!ModelState.IsValid)
//            {
//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            // 🔹 Get Selected Academic Year
//            var academicYear = await _context.tbl_AcademicYear
//                .FirstOrDefaultAsync(a => a.AcademicYearId == vm.AcademicYearId);

//            if (academicYear == null)
//            {
//                ModelState.AddModelError("", "Invalid Academic Year.");
//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            // DATE VALIDATION LOGIC
//            if (vm.ExamStartDate < academicYear.StartDate ||
//                vm.ExamEndDate > academicYear.EndDate)
//            {
//                ModelState.AddModelError("",
//                    $"Exam dates must be between {academicYear.StartDate:dd-MMM-yyyy} and {academicYear.EndDate:dd-MMM-yyyy} current academic year");

//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            if (vm.ExamStartDate > vm.ExamEndDate)
//            {
//                ModelState.AddModelError("", "Start Date cannot be greater than End Date.");
//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            var schedule = new ScheduleExam
//            {
//                ExamId = vm.ExamId,
//                ClassId = vm.ClassId,
//                AcademicYearId = vm.AcademicYearId,
//                ExamStartDate = vm.ExamStartDate,
//                ExamEndDate = vm.ExamEndDate,
//                IsPublished = vm.IsPublished,
//                IsActive = true,
//                CreatedOn = DateTime.Now,
//                CreatedBy = 1
//            };
//            _context.tbl_ScheduleExam.Add(schedule);
//            await _context.SaveChangesAsync();

//            return RedirectToAction("Index");
//        }

//        public IActionResult Schedules()
//        {
//            var data = (from s in _context.tbl_ScheduleExam
//                        join e in _context.tbl_Exam on s.ExamId equals e.ExamId
//                        join c in _context.tbl_ClassLevel on s.ClassId equals c.ClassId
//                        join a in _context.tbl_AcademicYear on s.AcademicYearId equals a.AcademicYearId
//                        select new ExamListViewModel
//                        {
//                            ScheduleExamId = s.ScheduleExamId,
//                            ExamName = e.ExamName,
//                            ClassName = c.ClassName,
//                            AcademicYear = a.YearName,
//                            StartDate = s.ExamStartDate,
//                            EndDate = s.ExamEndDate,
//                            IsPublished = s.IsPublished,
//                            IsActive = s.IsActive
//                        }).ToList();
//            return View(data);
//        }
//        public IActionResult Scheduling()
//        {
//            var vm = new ScheduleExamViewModel
//            {
//                ExamStartDate = DateTime.Today,
//                ExamEndDate = DateTime.Today.AddMonths(1),
//                Exams = _context.tbl_Exam
//                    .Where(x => x.IsActive)
//                    .Select(e => new SelectListItem
//                    {
//                        Value = e.ExamId.ToString(),
//                        Text = e.ExamName
//                    }).ToList(),
//                Classes = _context.tbl_ClassLevel
//                    .Select(c => new SelectListItem
//                    {
//                        Value = c.ClassId.ToString(),
//                        Text = c.ClassName
//                    }).ToList(),
//                AcademicYears = _context.tbl_AcademicYear
//                .Select(a => new SelectListItem
//                {
//                    Value = a.AcademicYearId.ToString(),
//                    Text = a.YearName
//                }).ToList(),
//                IsActive = true
//            };
//            return View(vm);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Scheduling(ScheduleExamViewModel vm)
//        {
//            if (!ModelState.IsValid)
//            {
//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            // 🔹 Get Selected Academic Year
//            var academicYear = await _context.tbl_AcademicYear
//                .FirstOrDefaultAsync(a => a.AcademicYearId == vm.AcademicYearId);

//            if (academicYear == null)
//            {
//                ModelState.AddModelError("", "Invalid Academic Year.");
//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            // DATE VALIDATION LOGIC
//            if (vm.ExamStartDate < academicYear.StartDate ||
//                vm.ExamEndDate > academicYear.EndDate)
//            {
//                ModelState.AddModelError("",
//                    $"Exam dates must be between {academicYear.StartDate:dd-MMM-yyyy} and {academicYear.EndDate:dd-MMM-yyyy} current academic year");

//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            if (vm.ExamStartDate > vm.ExamEndDate)
//            {
//                ModelState.AddModelError("", "Start Date cannot be greater than End Date.");
//                LoadDropdowns(vm);
//                return View(vm);
//            }
//            var schedule = new ScheduleExam
//            {
//                ExamId = vm.ExamId,
//                ClassId = vm.ClassId,
//                AcademicYearId = vm.AcademicYearId,
//                ExamStartDate = vm.ExamStartDate,
//                ExamEndDate = vm.ExamEndDate,
//                IsPublished = vm.IsPublished,
//                IsActive = true,
//                CreatedOn = DateTime.Now,
//                CreatedBy = 1
//            };
//            _context.tbl_ScheduleExam.Add(schedule);
//            await _context.SaveChangesAsync();

//            return RedirectToAction("Index");
//        }
//        // GET: ExamController/Edit/5
//        public IActionResult Edit(int id)
//        {
//            var schedule = _context.tbl_ScheduleExam
//                .FirstOrDefault(e => e.ScheduleExamId == id);

//            if (schedule == null)
//                return NotFound();

//            if (schedule.IsPublished)
//            {
//                TempData["Error"] = "Published exams cannot be edited.";
//                return RedirectToAction("Index");
//            }

//            var vm = new ScheduleExamViewModel
//            {
//                ScheduleExamId = schedule.ScheduleExamId,
//                ExamId = schedule.ExamId,
//                ClassId = schedule.ClassId,
//                AcademicYearId = schedule.AcademicYearId,
//                ExamStartDate = schedule.ExamStartDate,
//                ExamEndDate = schedule.ExamEndDate,
//                IsPublished = schedule.IsPublished,
//                IsActive = schedule.IsActive,

//                Exams = _context.tbl_Exam
//                    .Where(x => x.IsActive)
//                    .Select(e => new SelectListItem
//                    {
//                        Value = e.ExamId.ToString(),
//                        Text = e.ExamName
//                    }).ToList(),

//                Classes = _context.tbl_ClassLevel
//                    .Select(c => new SelectListItem
//                    {
//                        Value = c.ClassId.ToString(),
//                        Text = c.ClassName
//                    }).ToList(),

//                AcademicYears = _context.tbl_AcademicYear
//                    .Select(a => new SelectListItem
//                    {
//                        Value = a.AcademicYearId.ToString(),
//                        Text = a.YearName
//                    }).ToList()
//            };

//            return View(vm);
//        }

//        // POST: ExamController/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, ScheduleExamViewModel vm)
//        {
//            if (!ModelState.IsValid)
//                return View(vm);

//            var schedule = await _context.tbl_ScheduleExam
//                .FindAsync(id);

//            if (schedule == null)
//                return NotFound();

//            if (schedule.IsPublished)
//            {
//                TempData["Error"] = "Published exams cannot be edited.";
//                return RedirectToAction("Index");
//            }
//            schedule.ExamEndDate = vm.ExamEndDate;
//            schedule.IsPublished = vm.IsPublished;
//            schedule.ModifiedBy = 1;
//            schedule.ModifiedOn = DateTime.Now;

//            await _context.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }

//        // GET: ExamController/Delete/5
//        public ActionResult Delete(int id)
//        {
//            return View();
//        }

//        // POST: ExamController/Delete/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Delete(int id, IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        private void LoadDropdowns(ScheduleExamViewModel vm)
//        {
//            vm.Exams = _context.tbl_Exam
//                .Where(e => e.IsActive)
//                .Select(e => new SelectListItem
//                {
//                    Value = e.ExamId.ToString(),
//                    Text = e.ExamName
//                }).ToList();

//            vm.Classes = _context.tbl_ClassLevel
//                .Select(c => new SelectListItem
//                {
//                    Value = c.ClassId.ToString(),
//                    Text = c.ClassName
//                }).ToList();

//            vm.AcademicYears = _context.tbl_AcademicYear
//                .Where(a => a.IsActive)
//                .Select(a => new SelectListItem
//                {
//                    Value = a.AcademicYearId.ToString(),
//                    Text = a.YearName
//                }).ToList();
//        }
//    }
//}
#endregion
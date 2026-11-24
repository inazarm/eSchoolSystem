using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using eSchoolSystem.Services;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PdfParagraph = iText.Layout.Element.Paragraph;
using PdfTable = iText.Layout.Element.Table;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class ResultController : BaseController
    {
        private readonly SMSDBContext _context;
        private readonly AppInfoService _appInfoService;
        private readonly IResultModuleService _resultModuleService;

        public ResultController(SMSDBContext context, AppInfoService appInfoService, IResultModuleService resultModuleService)
        {
            _context = context;
            _appInfoService = appInfoService;
            _resultModuleService = resultModuleService;

        }

        public IActionResult Index()
        {
            var result = _context.tbl_ExamResult
                .Include(r => r.Student)
                .GroupBy(r => new { r.StudentId, r.Student.FullName })
                .Select(g => new
                {
                    StudentId = g.Key.StudentId,
                    StudentName = g.Key.FullName,
                    TotalObtained = g.Sum(x => x.MarksObtained ?? 0m),
                    TotalMarks = g.Sum(x => x.TotalMarks)
                })
                .AsEnumerable()
                .Select(g => new StudentResultSummaryVM
                {
                    StudentId = g.StudentId,
                    StudentName = g.StudentName,
                    TotalObtained = g.TotalObtained,
                    TotalMarks = g.TotalMarks,
                    Percentage = g.TotalMarks == 0m ? 0m : (g.TotalObtained / g.TotalMarks) * 100m,
                    Grade = g.TotalMarks == 0m ? "N/A" : CalculateGrade((g.TotalObtained / g.TotalMarks) * 100m)
                })
                .OrderBy(x => x.StudentName)
                .ToList();

            return View(result);
        }

        public IActionResult Details(int studentId)
        {
            var studentName = _context.tbl_Student
                .Where(s => s.StudentId == studentId)
                .Select(s => s.FullName)
                .FirstOrDefault();

            if (studentName == null)
            {
                return NotFound("Student not found.");
            }

            var result = _context.tbl_ExamResult
                .Where(r => r.StudentId == studentId)
                .OrderBy(r => r.Course.CourseName)
                .Select(r => new
                {
                    Subject = r.Course.CourseName,
                    r.MarksObtained,
                    r.TotalMarks,
                    r.Percentage,
                    r.Grade
                })
                .ToList();

            ViewBag.StudentName = studentName;
            return View(result);
        }

        public IActionResult Create()
        {
            return View(BuildResultEntryVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentResultEntryViewModel vm)
        {
            if (vm == null)
            {
                TempData["Error"] = "Invalid request.";
                return RedirectToAction(nameof(Create));
            }
            var promotion = _context.tbl_Promotion
                .FirstOrDefault(p =>
                    p.StudentId == vm.StudentId &&
                    p.ClassId == vm.ClassId &&
                    p.AcademicYearId == vm.AcademicYearId &&
                    p.IsActive);
            if (promotion == null)
            {
                ModelState.AddModelError("", "Student promotion record was not found for selected class and academic year.");
                ReloadResultEntryDropdowns(vm);
                return View(vm);
            }
            if (_resultModuleService.IsResultLocked(vm.AcademicYearId, vm.ExamId, vm.ClassId))
            {
                ModelState.AddModelError("", "This result has been locked/published. Please unlock it before editing marks.");
                ReloadResultEntryDropdowns(vm);
                return View(vm);
            }
            if (vm.Subjects == null || !vm.Subjects.Any())
            {
                ModelState.AddModelError("", "No subjects were loaded. Please select academic year, class, exam and student again.");
                ReloadResultEntryDropdowns(vm);
                return View(vm);
            }
            foreach (var subject in vm.Subjects)
            {
                if (!subject.IsAbsent && !subject.MarksObtained.HasValue)
                {
                    continue;
                }

                if (subject.TotalMarks <= 0)
                {
                    ModelState.AddModelError("", $"Total marks must be greater than zero for {subject.CourseName}.");
                    continue;
                }

                if (subject.IsAbsent)
                {
                    subject.MarksObtained = 0m;
                }

                var obtained = subject.MarksObtained ?? 0m;

                if (obtained < 0 || obtained > subject.TotalMarks)
                {
                    ModelState.AddModelError("", $"Obtained marks for {subject.CourseName} must be between 0 and {subject.TotalMarks}.");
                    continue;
                }
            }
            if (!ModelState.IsValid)
            {
                ReloadResultEntryDropdowns(vm);
                return View(vm);
            }
            foreach (var subject in vm.Subjects)
            {
                if (!subject.IsAbsent && !subject.MarksObtained.HasValue)
                {
                    continue;
                }
                var obtained = subject.IsAbsent ? 0m : (subject.MarksObtained ?? 0m);
                var percentage = subject.TotalMarks == 0m ? 0m : (obtained / subject.TotalMarks) * 100m;
                var existing = _context.tbl_ExamResult
                    .FirstOrDefault(r =>
                        r.PromotionId == promotion.PromotionId &&
                        r.ExamId == vm.ExamId &&
                        r.CourseId == subject.CourseId);

                var gradeResult = CalculateGradeResult(percentage);
                if (existing != null)
                {
                    existing.MarksObtained = obtained;
                    existing.TotalMarks = subject.TotalMarks;
                    existing.Percentage = percentage;
                    existing.Grade = gradeResult.GradeName;
                    existing.IsPassed = gradeResult.IsPass;
                    existing.IsAbsent = subject.IsAbsent;
                    existing.ModifiedOn = DateTime.Now;
                    existing.ModifiedBy = 1;
                }
                else
                {
                    _context.tbl_ExamResult.Add(new ExamResult
                    {
                        PromotionId = promotion.PromotionId,
                        StudentId = vm.StudentId,
                        ExamId = vm.ExamId,
                        CourseId = subject.CourseId,
                        TotalMarks = subject.TotalMarks,
                        MarksObtained = obtained,
                        Percentage = percentage,
                        Grade = gradeResult.GradeName,
                        IsPassed = gradeResult.IsPass,
                        IsAbsent = subject.IsAbsent,
                        CreatedBy = 1
                    });
                }
            }

            _context.SaveChanges();
            TempData["Success"] = "Student result saved successfully.";
            return RedirectToAction(nameof(Create));
        }

        public IActionResult GetExamsByClass(int classId, int academicYearId)
        {
            var exams = _context.tbl_ScheduleExam
                .Include(e => e.Exam)
                .Where(e => e.ClassId == classId
                         && e.AcademicYearId == academicYearId
                         && e.IsActive
                         && !e.IsDeleted
                         && e.Exam.IsActive
                         && !e.Exam.IsDeleted)
                .Select(e => new
                {
                    examId = e.ExamId,
                    examName = e.Exam.ExamName
                })
                .Distinct()
                .OrderBy(e => e.examName)
                .ToList();

            return Json(exams);
        }

        public IActionResult GetExamsByYear(int academicYearId, int? classId)
        {
            var query = _context.tbl_ScheduleExam
                .Include(e => e.Exam)
                .Where(e => e.AcademicYearId == academicYearId
                         && e.IsActive
                         && !e.IsDeleted
                         && e.Exam.IsActive
                         && !e.Exam.IsDeleted);

            if (classId.HasValue)
            {
                query = query.Where(e => e.ClassId == classId.Value);
            }

            var exams = query
                .Select(e => new
                {
                    examId = e.ExamId,
                    examName = e.Exam.ExamName
                })
                .Distinct()
                .OrderBy(e => e.examName)
                .ToList();

            return Json(exams);
        }

        public IActionResult GetStudentsByClass(int classId, int academicYearId)
        {
            var students = _context.tbl_Promotion
                .Where(p => p.ClassId == classId
                         && p.AcademicYearId == academicYearId
                         && p.IsActive
                         && p.Student.IsActive
                         && !p.Student.IsDeleted)
                .Select(p => new
                {
                    studentId = p.StudentId,
                    studentName = p.Student.FullName,
                    rollNo = p.RollNo
                })
                .Distinct()
                .OrderBy(p => p.rollNo)
                .ThenBy(p => p.studentName)
                .ToList();

            return Json(students);
        }

        [HttpGet]
        public IActionResult LoadSubjects(int classId, int studentId, int examId, int academicYearId)
        {
            var promotion = _context.tbl_Promotion
                .FirstOrDefault(p => p.ClassId == classId
                                  && p.StudentId == studentId
                                  && p.AcademicYearId == academicYearId
                                  && p.IsActive);

            if (promotion == null)
            {
                return PartialView("_SubjectEntry", new StudentResultEntryViewModel
                {
                    Subjects = new List<SubjectMarkEntry>()
                });
            }

            var subjects = _context.tbl_CoursesClass
                .Where(x => x.ClassId == classId && x.Course.CourseStatus && !x.Course.IsDeleted)
                .Select(x => new SubjectMarkEntry
                {
                    CourseId = x.CourseId,
                    CourseName = x.Course.CourseName,
                    TotalMarks = 100m
                })
                .OrderBy(x => x.CourseName)
                .ToList();

            var existingResults = _context.tbl_ExamResult
                .Where(r => r.PromotionId == promotion.PromotionId && r.ExamId == examId)
                .ToList();

            foreach (var subject in subjects)
            {
                var result = existingResults.FirstOrDefault(r => r.CourseId == subject.CourseId);
                if (result != null)
                {
                    subject.MarksObtained = result.MarksObtained;
                    subject.TotalMarks = result.TotalMarks;
                    subject.Percentage = result.Percentage;
                    subject.Grade = result.Grade;
                    subject.IsAbsent = result.IsAbsent;
                }
            }

            return PartialView("_SubjectEntry", new StudentResultEntryViewModel
            {
                Subjects = subjects
            });
        }

        public IActionResult EnterStudentResult(int examId, int studentId)
        {
            var student = _context.tbl_Student.Find(studentId);
            var exam = _context.tbl_ScheduleExam
                .Include(e => e.ClassLevel)
                .FirstOrDefault(e => e.ExamId == examId && e.IsActive && !e.IsDeleted);

            if (student == null || exam == null)
            {
                return NotFound("Student or exam was not found.");
            }

            var subjects = _context.tbl_CoursesClass
                .Where(cc => cc.ClassId == exam.ClassId && cc.Course.CourseStatus && !cc.Course.IsDeleted)
                .Select(cc => cc.Course)
                .OrderBy(c => c.CourseName)
                .ToList();

            var vm = new StudentResultEntryViewModel
            {
                ExamId = examId,
                StudentId = studentId,
                StudentName = student.FullName,
                Subjects = subjects.Select(s => new SubjectMarkEntry
                {
                    CourseId = s.CourseId,
                    CourseName = s.CourseName,
                    TotalMarks = 100m
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnterStudentResult(StudentResultEntryViewModel vm)
        {
            if (vm?.Subjects == null || !vm.Subjects.Any())
            {
                TempData["Error"] = "No subject marks found.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var subject in vm.Subjects)
            {
                var obtained = subject.MarksObtained ?? 0m;
                if (subject.TotalMarks <= 0 || obtained < 0 || obtained > subject.TotalMarks)
                {
                    ModelState.AddModelError("", $"Invalid marks for {subject.CourseName}.");
                    return View(vm);
                }

                var percentage = (obtained / subject.TotalMarks) * 100m;
                var existing = await _context.tbl_ExamResult
                    .FirstOrDefaultAsync(r => r.StudentId == vm.StudentId
                                           && r.ExamId == vm.ExamId
                                           && r.CourseId == subject.CourseId);

                if (existing != null)
                {
                    existing.MarksObtained = obtained;
                    existing.TotalMarks = subject.TotalMarks;
                    existing.Percentage = percentage;
                    existing.Grade = CalculateGrade(percentage);
                    existing.IsPassed = percentage >= 40m;
                    existing.ModifiedOn = DateTime.Now;
                    existing.ModifiedBy = 1;
                }
                else
                {
                    _context.tbl_ExamResult.Add(new ExamResult
                    {
                        ExamId = vm.ExamId,
                        StudentId = vm.StudentId,
                        CourseId = subject.CourseId,
                        MarksObtained = obtained,
                        TotalMarks = subject.TotalMarks,
                        Percentage = percentage,
                        Grade = CalculateGrade(percentage),
                        IsPassed = percentage >= 40m,
                        CreatedBy = 1
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Student result saved successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ResultEntryInBulk()
        {
            return View(BuildResultEntryVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResultEntryInBulk(BulkResultViewModel vm)
        {
            if (vm == null || vm.Students == null || !vm.Students.Any())
            {
                TempData["Error"] = "No marks were submitted.";
                return RedirectToAction(nameof(ResultEntryInBulk));
            }

            int savedCount = 0;
            if (_resultModuleService.IsResultLocked(vm.AcademicYearId, vm.ExamId, vm.ClassId))
            {
                TempData["Error"] = "This result has been locked/published. Please unlock it before editing marks.";
                return RedirectToAction(nameof(ResultEntryInBulk));
            }

            foreach (var student in vm.Students)
            {
                var promotion = _context.tbl_Promotion
                    .FirstOrDefault(p =>
                        p.StudentId == student.StudentId &&
                        p.ClassId == vm.ClassId &&
                        p.AcademicYearId == vm.AcademicYearId &&
                        p.IsActive);

                if (promotion == null)
                {
                    continue;
                }

                foreach (var mark in student.Marks)
                {
                    if (!mark.MarksObtained.HasValue && !mark.IsAbsent)
                    {
                        continue;
                    }

                    var totalMarks = mark.TotalMarks <= 0 ? 100m : mark.TotalMarks;
                    var obtained = mark.IsAbsent ? 0m : mark.MarksObtained.Value;

                    if (obtained < 0 || obtained > totalMarks)
                    {
                        TempData["Error"] = $"Marks cannot be greater than total marks for student {student.StudentName}.";
                        return RedirectToAction(nameof(ResultEntryInBulk));
                    }

                    var percentage = totalMarks == 0m
                        ? 0m
                        : (obtained / totalMarks) * 100m;

                    var existing = _context.tbl_ExamResult
                        .FirstOrDefault(r =>
                            r.PromotionId == promotion.PromotionId &&
                            r.ExamId == vm.ExamId &&
                            r.CourseId == mark.CourseId);

                    if (existing != null)
                    {
                        existing.MarksObtained = obtained;
                        existing.TotalMarks = totalMarks;
                        existing.Percentage = percentage;
                        existing.Grade = CalculateGrade(percentage);
                        existing.IsPassed = percentage >= 40m;
                        existing.IsAbsent = mark.IsAbsent;
                        existing.ModifiedOn = DateTime.Now;
                        existing.ModifiedBy = 1;
                    }
                    else
                    {
                        var result = new ExamResult
                        {
                            PromotionId = promotion.PromotionId,
                            StudentId = student.StudentId,
                            ExamId = vm.ExamId,
                            CourseId = mark.CourseId,
                            MarksObtained = obtained,
                            TotalMarks = totalMarks,
                            Percentage = percentage,
                            Grade = CalculateGrade(percentage),
                            IsPassed = percentage >= 40m,
                            IsAbsent = mark.IsAbsent,
                            CreatedBy = 1
                        };

                        _context.tbl_ExamResult.Add(result);
                    }

                    savedCount++;
                }
            }

            if (savedCount == 0)
            {
                TempData["Error"] = "No valid marks were entered. Please enter marks or mark students as absent.";
                return RedirectToAction(nameof(ResultEntryInBulk));
            }

            _context.SaveChanges();

            TempData["Success"] = "Bulk result saved successfully.";
            return RedirectToAction(nameof(ResultEntryInBulk));
        }

        public IActionResult LoadBulkResultGrid(int classId, int examId, int academicYearId)
        {
            var promotions = _context.tbl_Promotion
                .Where(p => p.ClassId == classId
                         && p.AcademicYearId == academicYearId
                         && p.IsActive
                         && p.Student.IsActive
                         && !p.Student.IsDeleted)
                .Select(p => new
                {
                    p.PromotionId,
                    p.StudentId,
                    p.RollNo,
                    StudentName = p.Student.FullName
                })
                .OrderBy(p => p.RollNo)
                .ThenBy(p => p.StudentName)
                .ToList();

            var subjects = _context.tbl_CoursesClass
                .Where(x => x.ClassId == classId
                         && x.Course.CourseStatus
                         && !x.Course.IsDeleted)
                .Select(x => new SubjectMarkEntry
                {
                    CourseId = x.CourseId,
                    CourseName = x.Course.CourseName,
                    TotalMarks = 100m
                })
                .OrderBy(x => x.CourseName)
                .ToList();

            var promotionIds = promotions.Select(p => p.PromotionId).ToList();

            var existingResults = _context.tbl_ExamResult
                .Where(r => promotionIds.Contains(r.PromotionId)
                         && r.ExamId == examId)
                .ToList();

            var vm = new BulkResultViewModel
            {
                AcademicYearId = academicYearId,
                ClassId = classId,
                ExamId = examId,
                Subjects = subjects,

                Students = promotions.Select(p => new BulkStudentModel
                {
                    StudentId = p.StudentId,

                    StudentName = p.RollNo > 0
                        ? p.RollNo + " - " + p.StudentName
                        : p.StudentName,

                    Marks = subjects.Select(s =>
                    {
                        var existing = existingResults
                            .FirstOrDefault(r =>
                                r.PromotionId == p.PromotionId &&
                                r.CourseId == s.CourseId);

                        return new StudentBulkMarkModel
                        {
                            CourseId = s.CourseId,
                            TotalMarks = existing?.TotalMarks ?? s.TotalMarks,
                            MarksObtained = existing?.MarksObtained,
                            IsAbsent = existing?.IsAbsent ?? false
                        };
                    }).ToList()

                }).ToList()
            };

            return PartialView("_BulkResultGrid", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkEntry(BulkResultEntryViewModel vm)
        {
            if (vm?.Students == null || !vm.Students.Any())
            {
                TempData["Error"] = "No students found for bulk entry.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var student in vm.Students)
            {
                var obtained = student.MarksObtained;
                if (student.TotalMarks <= 0 || obtained < 0 || obtained > student.TotalMarks)
                {
                    ModelState.AddModelError("", "Invalid marks found.");
                    return View(vm);
                }

                var percentage = (obtained / student.TotalMarks) * 100m;
                var existing = await _context.tbl_ExamResult
                    .FirstOrDefaultAsync(r => r.ExamId == vm.ExamId
                                           && r.StudentId == student.StudentId
                                           && r.CourseId == vm.CourseId);

                if (existing != null)
                {
                    existing.MarksObtained = obtained;
                    existing.TotalMarks = student.TotalMarks;
                    existing.Percentage = percentage;
                    existing.Grade = CalculateGrade(percentage);
                    existing.IsPassed = percentage >= 40m;
                    existing.ModifiedOn = DateTime.Now;
                    existing.ModifiedBy = 1;
                }
                else
                {
                    _context.tbl_ExamResult.Add(new ExamResult
                    {
                        ExamId = vm.ExamId,
                        StudentId = student.StudentId,
                        CourseId = vm.CourseId,
                        MarksObtained = obtained,
                        TotalMarks = student.TotalMarks,
                        Percentage = percentage,
                        Grade = CalculateGrade(percentage),
                        IsPassed = percentage >= 40m,
                        CreatedBy = 1
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Bulk result saved successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ResultCard(int studentId)
        {
            var student = _context.tbl_Student
                .Where(s => s.StudentId == studentId)
                .Select(s => new
                {
                    s.StudentId,
                    s.FullName,
                    s.PhotoUrl
                })
                .FirstOrDefault();

            if (student == null)
            {
                return NotFound("Student not found.");
            }

            var results = _context.tbl_ExamResult
                .Where(r => r.StudentId == studentId)
                .OrderBy(r => r.Course.CourseName)
                .Select(r => new
                {
                    Subject = r.Course.CourseName,
                    r.MarksObtained,
                    r.TotalMarks,
                    r.Percentage,
                    r.Grade
                })
                .ToList();

            var totalObtained = results.Sum(x => x.MarksObtained ?? 0m);
            var totalMarks = results.Sum(x => x.TotalMarks);
            var percentage = totalMarks == 0m ? 0m : (totalObtained / totalMarks) * 100m;

            ViewBag.StudentName = student.FullName;
            ViewBag.TotalObtained = totalObtained;
            ViewBag.TotalMarks = totalMarks;
            ViewBag.Percentage = Math.Round(percentage, 2);
            ViewBag.Grade = CalculateGrade(percentage);
            ViewBag.StudentId = studentId;
            ViewBag.SchoolName = _appInfoService.GetAppName();
            ViewBag.PhotoUrl = string.IsNullOrWhiteSpace(student.PhotoUrl)
                ? Url.Content("~/images/studentprofile/profile-avatar.jpg")
                : Url.Content("~/images/studentprofile/" + student.PhotoUrl.TrimStart('/'));

            return View(results);
        }

        public IActionResult DownloadPdf(int studentId, string downloadToken = null)
        {
            var student = _context.tbl_Student.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null)
            {
                return NotFound("Student not found.");
            }

            var results = _context.tbl_ExamResult
                .Where(r => r.StudentId == studentId)
                .OrderBy(r => r.Course.CourseName)
                .Select(r => new
                {
                    Subject = r.Course.CourseName,
                    r.MarksObtained,
                    r.TotalMarks,
                    r.Percentage,
                    r.Grade
                })
                .ToList();

            var totalObtained = results.Sum(x => x.MarksObtained ?? 0m);
            var totalMarks = results.Sum(x => x.TotalMarks);
            var percentage = totalMarks == 0m ? 0m : (totalObtained / totalMarks) * 100m;
            var applicationName = _appInfoService.GetAppName();

            using (var stream = new MemoryStream())
            {
                var primaryColor = new DeviceRgb(13, 110, 253);
                var lightPrimary = new DeviceRgb(232, 241, 255);
                var lightGray = new DeviceRgb(248, 249, 250);
                var borderColor = new DeviceRgb(222, 226, 230);

                var boldFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);
                var normalFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);

                var writer = new PdfWriter(stream);
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf);
                pdf.AddNewPage();
                document.SetMargins(28, 28, 35, 28);

                var page = pdf.GetFirstPage();
                var pageSize = pdf.GetDefaultPageSize();
                var canvasBorder = new iText.Kernel.Pdf.Canvas.PdfCanvas(page);
                var rect = new iText.Kernel.Geom.Rectangle(18, 18, pageSize.GetWidth() - 36, pageSize.GetHeight() - 36);
                canvasBorder.SetStrokeColor(primaryColor).SetLineWidth(1.2f).Rectangle(rect).Stroke();

                var headerTable = new PdfTable(new float[] { 1.2f, 5f, 1.2f }).UseAllAvailableWidth();
                headerTable.SetBackgroundColor(primaryColor);

                var logoPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "LA_Logo_Transparent.png");
                var logoCell = new Cell()
                    .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                    .SetPadding(8)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                    .SetTextAlignment(TextAlignment.LEFT);

                if (System.IO.File.Exists(logoPath))
                {
                    var logo = new Image(ImageDataFactory.Create(logoPath)).ScaleToFit(62, 62);
                    logoCell.Add(logo);
                }
                else
                {
                    logoCell.Add(new Paragraph(" "));
                }

                headerTable.AddCell(logoCell);
                headerTable.AddCell(new Cell()
                    .Add(new Paragraph(applicationName).SetFont(boldFont).SetFontSize(18).SetFontColor(ColorConstants.WHITE).SetTextAlignment(TextAlignment.CENTER).SetMarginBottom(2))
                    .Add(new Paragraph("Student Result Card").SetFont(normalFont).SetFontSize(11).SetFontColor(ColorConstants.WHITE).SetTextAlignment(TextAlignment.CENTER))
                    .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                    .SetPadding(8));

                headerTable.AddCell(new Cell()
                    .Add(new Paragraph("Grade").SetFont(normalFont).SetFontSize(9).SetFontColor(ColorConstants.WHITE).SetTextAlignment(TextAlignment.CENTER))
                    .Add(new Paragraph(CalculateGrade(percentage)).SetFont(boldFont).SetFontSize(18).SetFontColor(ColorConstants.WHITE).SetTextAlignment(TextAlignment.CENTER))
                    .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                    .SetPadding(8));

                document.Add(headerTable);
                document.Add(new Paragraph("\n"));

                var infoTable = new PdfTable(new float[] { 2.2f, 1.2f, 1.2f, 1.2f }).UseAllAvailableWidth();
                AddInfoCell(infoTable, "Student Name", student.FullName, boldFont, normalFont, lightPrimary, borderColor);
                AddInfoCell(infoTable, "Total Marks", FormatGrandNumber(totalMarks), boldFont, normalFont, lightGray, borderColor);
                AddInfoCell(infoTable, "Obtained", FormatGrandNumber(totalObtained), boldFont, normalFont, lightGray, borderColor);
                AddInfoCell(infoTable, "Percentage", Math.Round(percentage, 1) + "%", boldFont, normalFont, lightGray, borderColor);
                document.Add(infoTable);
                document.Add(new Paragraph("\n"));

                var table = new PdfTable(new float[] { 3.2f, 1.3f, 1.3f, 1.4f, 1.2f }).UseAllAvailableWidth();
                foreach (var h in new[] { "Subject", "Marks", "Total", "Percentage", "Grade" })
                {
                    table.AddHeaderCell(new Cell()
                        .Add(new Paragraph(h).SetFont(boldFont).SetFontColor(ColorConstants.WHITE))
                        .SetBackgroundColor(primaryColor)
                        .SetPadding(7)
                        .SetTextAlignment(TextAlignment.CENTER));
                }

                foreach (var item in results)
                {
                    table.AddCell(new Cell().Add(new Paragraph(item.Subject).SetFont(normalFont)).SetPadding(6));
                    table.AddCell(new Cell().Add(new Paragraph(FormatGrandNumber(item.MarksObtained ?? 0m)).SetFont(normalFont)).SetPadding(6).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(FormatGrandNumber(item.TotalMarks)).SetFont(normalFont)).SetPadding(6).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(Math.Round(item.Percentage ?? 0m, 1) + "%").SetFont(normalFont)).SetPadding(6).SetTextAlignment(TextAlignment.CENTER));

                    table.AddCell(new Cell()
                        .Add(new Paragraph(item.Grade ?? "-").SetFont(boldFont).SetFontColor(ColorConstants.WHITE))
                        .SetBackgroundColor(GetPdfGradeColor(item.Grade))
                        .SetPadding(6)
                        .SetTextAlignment(TextAlignment.CENTER));
                }

                document.Add(table);
                document.Add(new Paragraph("\n"));

                var finalTable = new PdfTable(new float[] { 1, 1, 1 }).UseAllAvailableWidth();
                finalTable.AddCell(SummaryCell("Total", $"{FormatGrandNumber(totalObtained)} / {FormatGrandNumber(totalMarks)}", boldFont, normalFont, lightPrimary, borderColor));
                finalTable.AddCell(SummaryCell("Percentage", Math.Round(percentage, 2) + "%", boldFont, normalFont, lightPrimary, borderColor));
                finalTable.AddCell(SummaryCell("Final Grade", CalculateGrade(percentage), boldFont, normalFont, lightPrimary, borderColor));
                document.Add(finalTable);

                document.Add(new Paragraph("\n\n\n"));
                var signTable = new PdfTable(new float[] { 1, 1 }).UseAllAvailableWidth();
                signTable.AddCell(new Cell().Add(new Paragraph("__________________\nTeacher Signature").SetFont(normalFont)).SetTextAlignment(TextAlignment.LEFT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                signTable.AddCell(new Cell().Add(new Paragraph("__________________\nPrincipal Signature").SetFont(normalFont)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                document.Add(signTable);

                document.Close();

                if (!string.IsNullOrEmpty(downloadToken))
                {
                    Response.Cookies.Append("downloadReady", downloadToken, new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddMinutes(1),
                        Path = "/",
                        HttpOnly = false,
                        SameSite = SameSiteMode.Lax
                    });
                }

                return File(stream.ToArray(), "application/pdf", $"ResultCard_{SafeFileName(student.FullName)}.pdf");
            }
        }

        public IActionResult GrandReport(int? academicYearId, int? examId, int? classId)
        {
            var vm = BuildGrandReport(academicYearId, examId, classId);
            return View(vm);
        }

        public IActionResult DownloadGrandReportPdf(int academicYearId, int examId, int? classId, string downloadToken = null)
        {
            var vm = BuildGrandReport(academicYearId, examId, classId);

            if (vm.Students == null || !vm.Students.Any())
            {
                TempData["Error"] = "No result data found for selected parameters.";
                return RedirectToAction(nameof(GrandReport), new { academicYearId, examId, classId });
            }

            using (var stream = new MemoryStream())
            {
                var boldFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);
                var normalFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);

                var writer = new PdfWriter(stream);
                var pdf = new PdfDocument(writer);
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());

                var document = new Document(pdf);
                document.SetMargins(18, 18, 18, 18);

                document.Add(new PdfParagraph((vm.ReportTitle ?? "GRAND RESULT").ToUpper())
                    .SetFont(boldFont)
                    .SetFontSize(13)
                    .SetUnderline()
                    .SetTextAlignment(TextAlignment.CENTER));

                document.Add(new PdfParagraph($"Academic Year: {vm.AcademicYearName ?? "-"}    Class: {vm.ClassName ?? "All Classes"}")
                    .SetFont(normalFont)
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(8));

                var widths = new List<float> { 0.9f, 3.5f, 1.1f, 0.8f, 0.7f };
                foreach (var subject in vm.Subjects)
                {
                    widths.Add(1.1f);
                }

                var table = new PdfTable(widths.ToArray()).UseAllAvailableWidth();
                table.SetFontSize(7.5f);

                AddGrandHeaderCell(table, "Roll No", boldFont);
                AddGrandHeaderCell(table, "Name", boldFont);
                AddGrandHeaderCell(table, "Obt Marks", boldFont);
                AddGrandHeaderCell(table, "%", boldFont);
                AddGrandHeaderCell(table, "Rank", boldFont);

                foreach (var subject in vm.Subjects)
                {
                    AddGrandHeaderCell(table, subject.CourseName, boldFont);
                }

                foreach (var row in vm.Students)
                {
                    bool topRank = row.Rank <= 3;
                    AddGrandBodyCell(table, row.RollNo.ToString(), normalFont, TextAlignment.CENTER, topRank);
                    AddGrandBodyCell(table, row.StudentName?.ToUpper() ?? "", normalFont, TextAlignment.CENTER, topRank);
                    AddGrandBodyCell(table, FormatGrandNumber(row.ObtainedMarks), normalFont, TextAlignment.CENTER, topRank);
                    AddGrandBodyCell(table, FormatGrandNumber(row.Percentage), normalFont, TextAlignment.CENTER, topRank);
                    AddGrandBodyCell(table, row.DisplayRank ?? "", normalFont, TextAlignment.CENTER, topRank);

                    foreach (var subject in vm.Subjects)
                    {
                        var text = row.SubjectMarks.ContainsKey(subject.CourseId) && row.SubjectMarks[subject.CourseId].HasValue
                            ? FormatGrandNumber(row.SubjectMarks[subject.CourseId].Value)
                            : "";

                        AddGrandBodyCell(table, text, normalFont, TextAlignment.CENTER, topRank);
                    }
                }

                document.Add(table);
                document.Close();

                if (!string.IsNullOrEmpty(downloadToken))
                {
                    Response.Cookies.Append("grandDownloadReady", downloadToken, new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddMinutes(1),
                        Path = "/",
                        HttpOnly = false,
                        SameSite = SameSiteMode.Lax
                    });
                }

                var fileName = classId.HasValue
                    ? $"GrandResult_Class_{classId}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
                    : $"GrandResult_AllClasses_{DateTime.Now:yyyyMMddHHmmss}.pdf";

                return File(stream.ToArray(), "application/pdf", fileName);
            }
        }

        private GrandReportVM BuildGrandReport1(int? academicYearId, int? examId, int? classId)
        {
            var vm = new GrandReportVM
            {
                AcademicYearId = academicYearId,
                ExamId = examId,
                ClassId = classId,
                AcademicYears = GetAcademicYearItems(academicYearId),
                Classes = GetClassItems(classId)
            };

            vm.Exams = GetExamItems(academicYearId, classId, examId);

            if (!academicYearId.HasValue || !examId.HasValue)
            {
                return vm;
            }

            vm.AcademicYearName = _context.tbl_AcademicYear
                .Where(x => x.AcademicYearId == academicYearId.Value)
                .Select(x => x.YearName)
                .FirstOrDefault();

            vm.ClassName = classId.HasValue
                ? _context.tbl_ClassLevel.Where(x => x.ClassId == classId.Value).Select(x => x.ClassName).FirstOrDefault()
                : "All Classes";

            var examName = _context.tbl_Exam
                .Where(x => x.ExamId == examId.Value)
                .Select(x => x.ExamName)
                .FirstOrDefault();

            vm.ReportTitle = string.IsNullOrWhiteSpace(examName) ? "GRAND RESULT" : examName + " RESULT";

            var resultQuery =
                from r in _context.tbl_ExamResult
                join s in _context.tbl_Student on r.StudentId equals s.StudentId
                join c in _context.tbl_Courses on r.CourseId equals c.CourseId
                join p in _context.tbl_Promotion on r.PromotionId equals p.PromotionId
                join cl in _context.tbl_ClassLevel on p.ClassId equals cl.ClassId
                where r.ExamId == examId.Value
                      && p.AcademicYearId == academicYearId.Value
                      && p.IsActive
                      && s.IsActive
                      && !s.IsDeleted
                      && c.CourseStatus
                      && !c.IsDeleted
                select new
                {
                    s.StudentId,
                    p.RollNo,
                    StudentName = s.FullName,
                    p.ClassId,
                    cl.ClassName,
                    c.CourseId,
                    c.CourseName,
                    MarksObtained = r.MarksObtained ?? 0m,
                    r.TotalMarks
                };

            if (classId.HasValue)
            {
                resultQuery = resultQuery.Where(x => x.ClassId == classId.Value);
            }

            var rows = resultQuery.ToList();
            if (!rows.Any())
            {
                return vm;
            }

            vm.Subjects = rows
                .GroupBy(x => new { x.CourseId, x.CourseName })
                .Select(g => new GrandSubjectColumnVM
                {
                    CourseId = g.Key.CourseId,
                    CourseName = g.Key.CourseName,
                    TotalMarks = g.Max(x => x.TotalMarks)
                })
                .OrderBy(x => x.CourseId)
                .ToList();

            vm.GrandTotalMarks = vm.Subjects.Sum(x => x.TotalMarks);

            var studentRows = rows
                .GroupBy(x => new { x.StudentId, x.RollNo, x.StudentName, x.ClassId, x.ClassName })
                .Select(g =>
                {
                    var subjectMarks = g
                        .GroupBy(x => x.CourseId)
                        .ToDictionary(x => x.Key, x => (decimal?)x.Sum(y => y.MarksObtained));

                    var obtained = g.Sum(x => x.MarksObtained);
                    var total = g.Sum(x => x.TotalMarks);
                    var percent = total == 0m ? 0m : (obtained / total) * 100m;

                    return new GrandStudentRowVM
                    {
                        StudentId = g.Key.StudentId,
                        RollNo = g.Key.RollNo,
                        StudentName = g.Key.StudentName,
                        ClassId = g.Key.ClassId,
                        ClassName = g.Key.ClassName,
                        ObtainedMarks = obtained,
                        TotalMarks = total,
                        Percentage = Math.Round(percent, 1),
                        SubjectMarks = subjectMarks
                    };
                })
                .OrderByDescending(x => x.ObtainedMarks)
                .ThenBy(x => x.RollNo)
                .ThenBy(x => x.StudentName)
                .ToList();

            int position = 1;
            int currentRank = 1;
            decimal? previousMarks = null;

            foreach (var row in studentRows)
            {
                if (!previousMarks.HasValue || row.ObtainedMarks != previousMarks.Value)
                {
                    currentRank = position;
                }

                row.Rank = currentRank;
                row.DisplayRank = currentRank <= 3 ? currentRank.ToString() : "";
                previousMarks = row.ObtainedMarks;
                position++;
            }

            vm.Students = studentRows;
            return vm;
        }

        private GrandReportVM BuildGrandReport(int? academicYearId, int? examId, int? classId)
        {
            var vm = new GrandReportVM
            {
                AcademicYearId = academicYearId,
                ExamId = examId,
                ClassId = classId,
                AcademicYears = GetAcademicYearItems(academicYearId),
                Classes = GetClassItems(classId)
            };

            vm.Exams = GetExamItems(academicYearId, classId, examId);

            if (!academicYearId.HasValue || !examId.HasValue)
            {
                return vm;
            }

            vm.AcademicYearName = _context.tbl_AcademicYear
                .Where(x => x.AcademicYearId == academicYearId.Value)
                .Select(x => x.YearName)
                .FirstOrDefault();

            vm.ClassName = classId.HasValue
                ? _context.tbl_ClassLevel
                    .Where(x => x.ClassId == classId.Value)
                    .Select(x => x.ClassName)
                    .FirstOrDefault()
                : "All Classes";

            var examName = _context.tbl_Exam
                .Where(x => x.ExamId == examId.Value)
                .Select(x => x.ExamName)
                .FirstOrDefault();

            vm.ReportTitle = string.IsNullOrWhiteSpace(examName)
                ? "GRAND RESULT"
                : examName + " RESULT";

            var resultQuery =
                from r in _context.tbl_ExamResult
                join s in _context.tbl_Student on r.StudentId equals s.StudentId
                join c in _context.tbl_Courses on r.CourseId equals c.CourseId
                join p in _context.tbl_Promotion on r.StudentId equals p.StudentId
                join cl in _context.tbl_ClassLevel on p.ClassId equals cl.ClassId
                where r.ExamId == examId.Value
                      && p.AcademicYearId == academicYearId.Value
                      && p.IsActive
                      && s.IsActive
                      && !s.IsDeleted
                      && c.CourseStatus
                      && !c.IsDeleted

                      // Important:
                      // If result has PromotionId, match it.
                      // If old result was saved with PromotionId = 0, still allow it by StudentId + AcademicYear.
                      && (r.PromotionId == p.PromotionId || r.PromotionId == 0)
                select new
                {
                    s.StudentId,
                    p.RollNo,
                    StudentName = s.FullName,
                    p.ClassId,
                    cl.ClassName,
                    c.CourseId,
                    c.CourseName,
                    MarksObtained = r.MarksObtained ?? 0m,
                    r.TotalMarks
                };

            if (classId.HasValue && classId.Value > 0)
            {
                resultQuery = resultQuery.Where(x => x.ClassId == classId.Value);
            }

            var rows = resultQuery.ToList();

            if (!rows.Any())
            {
                return vm;
            }

            vm.Subjects = rows
                .GroupBy(x => new { x.CourseId, x.CourseName })
                .Select(g => new GrandSubjectColumnVM
                {
                    CourseId = g.Key.CourseId,
                    CourseName = g.Key.CourseName,
                    TotalMarks = g.Max(x => x.TotalMarks)
                })
                .OrderBy(x => x.CourseId)
                .ToList();

            vm.GrandTotalMarks = vm.Subjects.Sum(x => x.TotalMarks);

            var studentRows = rows
                .GroupBy(x => new
                {
                    x.StudentId,
                    x.RollNo,
                    x.StudentName,
                    x.ClassId,
                    x.ClassName
                })
                .Select(g =>
                {
                    var subjectMarks = g
                        .GroupBy(x => x.CourseId)
                        .ToDictionary(
                            x => x.Key,
                            x => (decimal?)x.Sum(y => y.MarksObtained)
                        );

                    var obtained = g.Sum(x => x.MarksObtained);
                    var total = g.Sum(x => x.TotalMarks);

                    var percent = total == 0m
                        ? 0m
                        : (obtained / total) * 100m;

                    return new GrandStudentRowVM
                    {
                        StudentId = g.Key.StudentId,
                        RollNo = g.Key.RollNo,
                        StudentName = g.Key.StudentName,
                        ClassId = g.Key.ClassId,
                        ClassName = g.Key.ClassName,
                        ObtainedMarks = obtained,
                        TotalMarks = total,
                        Percentage = Math.Round(percent, 1),
                        SubjectMarks = subjectMarks
                    };
                })
                .OrderByDescending(x => x.ObtainedMarks)
                .ThenBy(x => x.RollNo)
                .ThenBy(x => x.StudentName)
                .ToList();

            int position = 1;
            int currentRank = 1;
            decimal? previousMarks = null;

            foreach (var row in studentRows)
            {
                if (!previousMarks.HasValue || row.ObtainedMarks != previousMarks.Value)
                {
                    currentRank = position;
                }

                row.Rank = currentRank;

                // Same style as MDCAT report: only top 3 ranks displayed.
                row.DisplayRank = currentRank <= 3 ? currentRank.ToString() : "";

                previousMarks = row.ObtainedMarks;
                position++;
            }

            vm.Students = studentRows;

            return vm;
        }
        private StudentResultEntryViewModel BuildResultEntryVm(int? academicYearId = null, int? classId = null, int? examId = null)
        {
            return new StudentResultEntryViewModel
            {
                AcademicYearId = academicYearId ?? 0,
                ClassId = classId ?? 0,
                ExamId = examId ?? 0,
                Subjects = new List<SubjectMarkEntry>(),
                AcademicYear = GetAcademicYearItems(academicYearId),
                Classes = GetClassItems(classId),
                Exams = GetExamItems(academicYearId, classId, examId),
                Students = GetStudentItems(academicYearId, classId, null)
            };
        }

        private void ReloadResultEntryDropdowns(StudentResultEntryViewModel vm)
        {
            vm.AcademicYear = GetAcademicYearItems(vm.AcademicYearId == 0 ? (int?)null : vm.AcademicYearId);
            vm.Classes = GetClassItems(vm.ClassId == 0 ? (int?)null : vm.ClassId);
            vm.Exams = GetExamItems(vm.AcademicYearId == 0 ? (int?)null : vm.AcademicYearId, vm.ClassId == 0 ? (int?)null : vm.ClassId, vm.ExamId == 0 ? (int?)null : vm.ExamId);
            vm.Students = GetStudentItems(vm.AcademicYearId == 0 ? (int?)null : vm.AcademicYearId, vm.ClassId == 0 ? (int?)null : vm.ClassId, vm.StudentId == 0 ? (int?)null : vm.StudentId);
        }

        private List<SelectListItem> GetAcademicYearItems(int? selectedId = null)
        {
            return _context.tbl_AcademicYear
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.AcademicYearId)
                .Select(x => new SelectListItem
                {
                    Value = x.AcademicYearId.ToString(),
                    Text = x.YearName,
                    Selected = selectedId.HasValue && x.AcademicYearId == selectedId.Value
                })
                .ToList();
        }

        private List<SelectListItem> GetClassItems(int? selectedId = null)
        {
            return _context.tbl_ClassLevel
                .Where(x => x.ClassStatus)
                .OrderBy(x => x.ClassNo)
                .Select(x => new SelectListItem
                {
                    Value = x.ClassId.ToString(),
                    Text = x.ClassName,
                    Selected = selectedId.HasValue && x.ClassId == selectedId.Value
                })
                .ToList();
        }

        private List<SelectListItem> GetExamItems(int? academicYearId, int? classId, int? selectedId = null)
        {
            var query = _context.tbl_ScheduleExam
                .Include(x => x.Exam)
                .Where(x => x.IsActive && !x.IsDeleted && x.Exam.IsActive && !x.Exam.IsDeleted);

            if (academicYearId.HasValue && academicYearId.Value > 0)
            {
                query = query.Where(x => x.AcademicYearId == academicYearId.Value);
            }

            if (classId.HasValue && classId.Value > 0)
            {
                query = query.Where(x => x.ClassId == classId.Value);
            }

            return query
                .Select(x => new { x.ExamId, ExamName = x.Exam.ExamName })
                .Distinct()
                .OrderBy(x => x.ExamName)
                .AsEnumerable()
                .Select(x => new SelectListItem
                {
                    Value = x.ExamId.ToString(),
                    Text = x.ExamName,
                    Selected = selectedId.HasValue && x.ExamId == selectedId.Value
                })
                .ToList();
        }

        private List<SelectListItem> GetStudentItems(int? academicYearId, int? classId, int? selectedId = null)
        {
            var query = _context.tbl_Promotion
                .Where(p => p.IsActive && p.Student.IsActive && !p.Student.IsDeleted);

            if (academicYearId.HasValue && academicYearId.Value > 0)
            {
                query = query.Where(p => p.AcademicYearId == academicYearId.Value);
            }

            if (classId.HasValue && classId.Value > 0)
            {
                query = query.Where(p => p.ClassId == classId.Value);
            }

            return query
                .Select(p => new { p.StudentId, p.RollNo, p.Student.FullName })
                .OrderBy(p => p.RollNo)
                .ThenBy(p => p.FullName)
                .AsEnumerable()
                .Select(p => new SelectListItem
                {
                    Value = p.StudentId.ToString(),
                    Text = (p.RollNo > 0 ? p.RollNo + " - " : "") + p.FullName,
                    Selected = selectedId.HasValue && p.StudentId == selectedId.Value
                })
                .ToList();
        }

        private static void AddInfoCell(PdfTable table, string label, string value,
            iText.Kernel.Font.PdfFont boldFont,
            iText.Kernel.Font.PdfFont normalFont,
            Color backgroundColor,
            Color borderColor)
        {
            table.AddCell(new Cell()
                .Add(new Paragraph(label).SetFont(normalFont).SetFontSize(8).SetFontColor(new DeviceRgb(108, 117, 125)))
                .Add(new Paragraph(value).SetFont(boldFont).SetFontSize(11))
                .SetBackgroundColor(backgroundColor)
                .SetBorder(new iText.Layout.Borders.SolidBorder(borderColor, 0.8f))
                .SetPadding(8));
        }

        private static Cell SummaryCell(string label, string value,
            iText.Kernel.Font.PdfFont boldFont,
            iText.Kernel.Font.PdfFont normalFont,
            Color backgroundColor,
            Color borderColor)
        {
            return new Cell()
                .Add(new Paragraph(label).SetFont(normalFont).SetFontSize(8).SetFontColor(new DeviceRgb(108, 117, 125)).SetTextAlignment(TextAlignment.CENTER))
                .Add(new Paragraph(value).SetFont(boldFont).SetFontSize(12).SetTextAlignment(TextAlignment.CENTER))
                .SetBackgroundColor(backgroundColor)
                .SetBorder(new iText.Layout.Borders.SolidBorder(borderColor, 0.8f))
                .SetPadding(8);
        }

        private static Color GetPdfGradeColor(string grade)
        {
            if (grade == "A") return new DeviceRgb(25, 135, 84);
            if (grade == "B") return new DeviceRgb(13, 110, 253);
            if (grade == "C") return new DeviceRgb(255, 193, 7);
            if (grade == "D") return new DeviceRgb(220, 53, 69);
            if (grade == "F") return new DeviceRgb(220, 53, 69);
            return new DeviceRgb(108, 117, 125);
        }

        private void AddGrandHeaderCell(PdfTable table, string text, iText.Kernel.Font.PdfFont font)
        {
            table.AddHeaderCell(new Cell()
                .Add(new PdfParagraph(text))
                .SetFont(font)
                .SetFontSize(7.5f)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                .SetBackgroundColor(ColorConstants.WHITE)
                .SetBorder(new iText.Layout.Borders.SolidBorder(ColorConstants.BLACK, 1.2f))
                .SetPadding(4));
        }

        private void AddGrandBodyCell(PdfTable table, string text, iText.Kernel.Font.PdfFont font, TextAlignment alignment, bool highlight)
        {
            var cell = new Cell()
                .Add(new PdfParagraph(text ?? ""))
                .SetFont(font)
                .SetFontSize(7.2f)
                .SetTextAlignment(alignment)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                .SetBorder(new iText.Layout.Borders.SolidBorder(ColorConstants.BLACK, 0.8f))
                .SetPadding(2.5f);

            if (highlight)
            {
                cell.SetBackgroundColor(ColorConstants.LIGHT_GRAY);
            }

            table.AddCell(cell);
        }

        private string CalculateGrade1(decimal percentage)
        {
            if (percentage >= 80m) return "A";
            if (percentage >= 70m) return "B";
            if (percentage >= 60m) return "C";
            if (percentage >= 50m) return "D";
            return "F";
        }

        private string CalculateGrade(decimal percentage)
        {
            return _resultModuleService.GetGrade(percentage).GradeName;
        }
        private string FormatGrandNumber(decimal value)
        {
            return value % 1m == 0m ? value.ToString("0") : value.ToString("0.0");
        }

        private GradeResult CalculateGradeResult(decimal percentage)
        {
            return _resultModuleService.GetGrade(percentage);
        }
        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Student";
            foreach (var c in System.IO.Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            return name.Replace(" ", "_");
        }
    }
}

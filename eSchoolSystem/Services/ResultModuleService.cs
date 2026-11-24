using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Properties;
using iText.Layout.Font;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Layout.Element;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Services
{
    public class ResultModuleService : IResultModuleService
    {
        private readonly SMSDBContext _context;

        public ResultModuleService(SMSDBContext context)
        {
            _context = context;
        }

        public GradeResult GetGrade(decimal percentage)
        {
            var grade = _context.Set<GradeSetup>()
                .Where(x => x.IsActive && percentage >= x.MinPercentage && percentage <= x.MaxPercentage)
                .OrderByDescending(x => x.MinPercentage)
                .FirstOrDefault();

            if (grade != null)
                return new GradeResult { GradeName = grade.GradeName, IsPass = grade.IsPass, GradePoint = grade.GradePoint };

            if (percentage >= 80m) return new GradeResult { GradeName = "A", IsPass = true };
            if (percentage >= 70m) return new GradeResult { GradeName = "B", IsPass = true };
            if (percentage >= 60m) return new GradeResult { GradeName = "C", IsPass = true };
            if (percentage >= 50m) return new GradeResult { GradeName = "D", IsPass = true };
            return new GradeResult { GradeName = "F", IsPass = false };
        }

        public bool IsResultLocked(int academicYearId, int examId, int classId)
        {
            return _context.Set<ResultPublish>()
                .Any(x => x.AcademicYearId == academicYearId && x.ExamId == examId && x.IsLocked && (x.ClassId == null || x.ClassId == classId));
        }

        public bool IsResultPublished(int academicYearId, int examId, int? classId)
        {
            return _context.Set<ResultPublish>()
                .Any(x => x.AcademicYearId == academicYearId && x.ExamId == examId && x.IsPublished && ((classId.HasValue && x.ClassId == classId.Value) || x.ClassId == null));
        }

        public ResultPublishVM BuildPublishVM(int? academicYearId, int? examId, int? classId)
        {
            var vm = new ResultPublishVM
            {
                AcademicYearId = academicYearId,
                ExamId = examId,
                ClassId = classId,
                AcademicYears = GetAcademicYearItems(academicYearId),
                Classes = GetClassItems(classId),
                Exams = GetExamItemsFromResultData(academicYearId, classId, examId),
                SummaryRows = GetResultSummaryRows()
            };

            if (!academicYearId.HasValue || !examId.HasValue)
            {
                vm.Status.Message = "Please select Academic Year and Exam/Test. Class is optional.";
                return vm;
            }

            var query = from r in _context.tbl_ExamResult
                        join p in _context.tbl_Promotion on r.PromotionId equals p.PromotionId
                        where p.AcademicYearId == academicYearId.Value && r.ExamId == examId.Value
                        select new { r.ExamResultId, r.StudentId, p.ClassId };

            if (classId.HasValue && classId.Value > 0)
                query = query.Where(x => x.ClassId == classId.Value);

            var totalRows = query.Count();
            var totalStudents = query.Select(x => x.StudentId).Distinct().Count();

            var publish = _context.Set<ResultPublish>()
                .FirstOrDefault(x => x.AcademicYearId == academicYearId.Value && x.ExamId == examId.Value && x.ClassId == classId);

            vm.Status = new ResultPublishStatusVM
            {
                ResultPublishId = publish?.ResultPublishId,
                HasResultData = totalRows > 0,
                TotalResultRows = totalRows,
                TotalStudents = totalStudents,
                IsPublished = publish?.IsPublished ?? false,
                IsLocked = publish?.IsLocked ?? false,
                PublishedOnText = publish?.PublishedOn?.ToString("dd-MMM-yyyy hh:mm tt"),
                Message = totalRows > 0 ? "Result data found. You can publish or lock this result." : "No result data found for selected parameters."
            };

            return vm;
        }

        public void PublishResult(int academicYearId, int examId, int? classId, int userId, bool lockResult)
        {
            EnsureResultDataExists(academicYearId, examId, classId);
            var publish = GetOrCreatePublishRow(academicYearId, examId, classId, userId);
            publish.IsPublished = true;
            publish.PublishedOn = DateTime.Now;
            publish.PublishedBy = userId;
            publish.IsLocked = lockResult || publish.IsLocked;
            publish.ModifiedOn = DateTime.Now;
            publish.ModifiedBy = userId;
            _context.SaveChanges();
        }

        public void UnpublishResult(int academicYearId, int examId, int? classId, int userId)
        {
            var publish = GetPublishRow(academicYearId, examId, classId);
            if (publish == null) return;
            publish.IsPublished = false;
            publish.PublishedOn = null;
            publish.PublishedBy = null;
            publish.ModifiedOn = DateTime.Now;
            publish.ModifiedBy = userId;
            _context.SaveChanges();
        }

        public void LockResult(int academicYearId, int examId, int? classId, int userId)
        {
            var publish = GetOrCreatePublishRow(academicYearId, examId, classId, userId);
            publish.IsLocked = true;
            publish.ModifiedOn = DateTime.Now;
            publish.ModifiedBy = userId;
            _context.SaveChanges();
        }

        public void UnlockResult(int academicYearId, int examId, int? classId, int userId)
        {
            var publish = GetPublishRow(academicYearId, examId, classId);
            if (publish == null) return;
            publish.IsLocked = false;
            publish.ModifiedOn = DateTime.Now;
            publish.ModifiedBy = userId;
            _context.SaveChanges();
        }

        public List<SelectListItem> GetAcademicYearItems(int? selectedId = null)
        {
            return _context.tbl_AcademicYear.Where(x => x.IsActive)
                .OrderByDescending(x => x.AcademicYearId)
                .Select(x => new SelectListItem { Value = x.AcademicYearId.ToString(), Text = x.YearName, Selected = selectedId.HasValue && x.AcademicYearId == selectedId.Value })
                .ToList();
        }

        public List<SelectListItem> GetClassItems(int? selectedId = null)
        {
            return _context.tbl_ClassLevel.Where(x => x.ClassStatus)
                .OrderBy(x => x.ClassNo)
                .Select(x => new SelectListItem { Value = x.ClassId.ToString(), Text = x.ClassName, Selected = selectedId.HasValue && x.ClassId == selectedId.Value })
                .ToList();
        }

        public List<SelectListItem> GetScheduledExamItems(int? academicYearId, int? classId, int? selectedId = null)
        {
            var query = _context.tbl_ScheduleExam.Include(x => x.Exam)
                .Where(x => x.IsActive && !x.IsDeleted && x.Exam.IsActive && !x.Exam.IsDeleted);

            if (academicYearId.HasValue && academicYearId.Value > 0) query = query.Where(x => x.AcademicYearId == academicYearId.Value);
            if (classId.HasValue && classId.Value > 0) query = query.Where(x => x.ClassId == classId.Value);

            return query.Select(x => new { x.ExamId, ExamName = x.Exam.ExamName }).Distinct().OrderBy(x => x.ExamName).AsEnumerable()
                .Select(x => new SelectListItem { Value = x.ExamId.ToString(), Text = x.ExamName, Selected = selectedId.HasValue && x.ExamId == selectedId.Value })
                .ToList();
        }

        public List<SelectListItem> GetExamItemsFromResultData(int? academicYearId, int? classId, int? selectedId = null)
        {
            var query = from r in _context.tbl_ExamResult
                        join p in _context.tbl_Promotion on r.PromotionId equals p.PromotionId
                        join e in _context.tbl_Exam on r.ExamId equals e.ExamId
                        where e.IsActive && !e.IsDeleted
                        select new { e.ExamId, e.ExamName, p.AcademicYearId, p.ClassId };

            if (academicYearId.HasValue && academicYearId.Value > 0) query = query.Where(x => x.AcademicYearId == academicYearId.Value);
            if (classId.HasValue && classId.Value > 0) query = query.Where(x => x.ClassId == classId.Value);

            return query.Select(x => new { x.ExamId, x.ExamName }).Distinct().OrderBy(x => x.ExamName).AsEnumerable()
                .Select(x => new SelectListItem { Value = x.ExamId.ToString(), Text = x.ExamName, Selected = selectedId.HasValue && x.ExamId == selectedId.Value })
                .ToList();
        }

        private List<ResultPublishSummaryRowVM> GetResultSummaryRows()
        {
            var rows = (from r in _context.tbl_ExamResult
                        join p in _context.tbl_Promotion on r.PromotionId equals p.PromotionId
                        join ay in _context.tbl_AcademicYear on p.AcademicYearId equals ay.AcademicYearId
                        join e in _context.tbl_Exam on r.ExamId equals e.ExamId
                        join cl in _context.tbl_ClassLevel on p.ClassId equals cl.ClassId
                        group new { r, p, ay, e, cl } by new { ay.AcademicYearId, ay.YearName, e.ExamId, e.ExamName, cl.ClassId, cl.ClassName } into g
                        select new ResultPublishSummaryRowVM
                        {
                            AcademicYearId = g.Key.AcademicYearId,
                            AcademicYearName = g.Key.YearName,
                            ExamId = g.Key.ExamId,
                            ExamName = g.Key.ExamName,
                            ClassId = g.Key.ClassId,
                            ClassName = g.Key.ClassName,
                            TotalStudents = g.Select(x => x.r.StudentId).Distinct().Count(),
                            TotalResultRows = g.Count()
                        }).ToList();

            var publishRows = _context.Set<ResultPublish>().ToList();
            foreach (var row in rows)
            {
                var exact = publishRows.FirstOrDefault(x => x.AcademicYearId == row.AcademicYearId && x.ExamId == row.ExamId && x.ClassId == row.ClassId);
                var allClass = publishRows.FirstOrDefault(x => x.AcademicYearId == row.AcademicYearId && x.ExamId == row.ExamId && x.ClassId == null);
                row.IsPublished = exact?.IsPublished ?? allClass?.IsPublished ?? false;
                row.IsLocked = exact?.IsLocked ?? allClass?.IsLocked ?? false;
            }
            return rows.OrderByDescending(x => x.AcademicYearId).ThenBy(x => x.ExamName).ThenBy(x => x.ClassName).ToList();
        }

        private ResultPublish GetPublishRow(int academicYearId, int examId, int? classId)
        {
            return _context.Set<ResultPublish>().FirstOrDefault(x => x.AcademicYearId == academicYearId && x.ExamId == examId && x.ClassId == classId);
        }

        private ResultPublish GetOrCreatePublishRow(int academicYearId, int examId, int? classId, int userId)
        {
            var publish = GetPublishRow(academicYearId, examId, classId);
            if (publish != null) return publish;
            publish = new ResultPublish { AcademicYearId = academicYearId, ExamId = examId, ClassId = classId, CreatedBy = userId, CreatedOn = DateTime.Now };
            _context.Set<ResultPublish>().Add(publish);
            return publish;
        }

        private void EnsureResultDataExists(int academicYearId, int examId, int? classId)
        {
            var query = from r in _context.tbl_ExamResult
                        join p in _context.tbl_Promotion on r.PromotionId equals p.PromotionId
                        where p.AcademicYearId == academicYearId && r.ExamId == examId
                        select new { p.ClassId };
            if (classId.HasValue && classId.Value > 0) query = query.Where(x => x.ClassId == classId.Value);
            if (!query.Any()) throw new InvalidOperationException("No result data found for selected parameters.");
        }

        //public async Task<List<ExamListViewModel>> GetExamsByYearAsync(int academicYearId, int? classId)
        //{
        //    var query = _context.tbl_ScheduleExam
        //        .Include(x => x.Exam)
        //        .Where(x => x.AcademicYearId == academicYearId
        //                 && x.IsActive
        //                 && !x.IsDeleted);

        //    if (classId.HasValue)
        //        query = query.Where(x => x.ClassId == classId.Value);

        //    return await query
        //        .Select(x => new ExamListViewModel
        //        {
        //            ExamId = x.ExamId,
        //            ExamName = x.Exam.ExamName
        //        })
        //        .Distinct()
        //        .OrderBy(x => x.ExamName)
        //        .ToListAsync();
        //}

        public async Task<List<ExamDropdownVM>> GetExamsByYearAsync(int academicYearId, int? classId)
        {
            var query = _context.tbl_ScheduleExam
                .Include(x => x.Exam)
                .Where(x => x.AcademicYearId == academicYearId
                         && x.IsActive
                         && !x.IsDeleted
                         && x.Exam.IsActive
                         && !x.Exam.IsDeleted);

            if (classId.HasValue && classId.Value > 0)
            {
                query = query.Where(x => x.ClassId == classId.Value);
            }

            return await query
                .Select(x => new
                {
                    x.ExamId,
                    x.Exam.ExamName
                })
                .Distinct()
                .OrderBy(x => x.ExamName)
                .Select(x => new ExamDropdownVM
                {
                    Value = x.ExamId,
                    Text = x.ExamName
                })
                .ToListAsync();
        }
        public async Task<GrandReportVM> GetGrandReportAsync(int? academicYearId, int? examId, int? classId)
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

            var rows = await resultQuery.ToListAsync();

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

        public async Task<byte[]> DownloadGrandReportPdfAsync(int academicYearId, int examId, int? classId)
        {
            var vm = await GetGrandReportAsync(academicYearId, examId, classId);

            if (vm.Students == null || !vm.Students.Any())
                throw new InvalidOperationException("No result data found for selected parameters.");

            using var stream = new MemoryStream();

            var boldFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);
            var normalFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);

            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            //pdf.SetDefaultPageSize(PageSize.A4.Rotate()); //landscape page
            pdf.SetDefaultPageSize(PageSize.A4); //portrait page

            var document = new Document(pdf);
            document.SetMargins(15, 10, 15, 10);

            document.Add(new Paragraph((vm.ReportTitle ?? "GRAND RESULT").ToUpper())
                .SetFont(boldFont)
                .SetFontSize(13)
                .SetUnderline()
                .SetTextAlignment(TextAlignment.CENTER));

            document.Add(new Paragraph($"Academic Year: {vm.AcademicYearName ?? "-"}    Class: {vm.ClassName ?? "All Classes"}")
                .SetFont(normalFont)
                .SetFontSize(8)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(8));

            var widths = new List<float> { 0.9f, 3.5f, 1.1f, 0.8f, 0.7f };

            foreach (var subject in vm.Subjects)
                widths.Add(1.1f);

            var table = new Table(widths.ToArray()).UseAllAvailableWidth();
            table.SetFontSize(6.5f);

            AddGrandHeaderCell(table, "Roll No", boldFont);
            AddGrandHeaderCell(table, "Name", boldFont);
            AddGrandHeaderCell(table, "Obt Marks", boldFont);
            AddGrandHeaderCell(table, "%", boldFont);
            AddGrandHeaderCell(table, "Rank", boldFont);

            foreach (var subject in vm.Subjects)
                AddGrandHeaderCell(table, subject.CourseName, boldFont);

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
                    var text = row.SubjectMarks.ContainsKey(subject.CourseId) &&
                               row.SubjectMarks[subject.CourseId].HasValue
                        ? FormatGrandNumber(row.SubjectMarks[subject.CourseId].Value)
                        : "";

                    AddGrandBodyCell(table, text, normalFont, TextAlignment.CENTER, topRank);
                }
            }

            document.Add(table);
            document.Close();

            return stream.ToArray();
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

        private void AddGrandHeaderCell(Table table, string text, iText.Kernel.Font.PdfFont font)
        {
            table.AddHeaderCell(
                new Cell()
                    .Add(new Paragraph(text).SetFont(font))
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY)
            );
        }
        private void AddGrandBodyCell(Table table, string text, iText.Kernel.Font.PdfFont font, TextAlignment alignment, bool topRank)
        {
            //var cell = new Cell()
            //    .Add(new Paragraph(text).SetFont(font))
            //    .SetTextAlignment(alignment);

            //if (topRank)
            //    cell.SetBackgroundColor(ColorConstants.YELLOW);

            //table.AddCell(cell);
            var cell = new Cell()
           .Add(new Paragraph(text).SetFont(font))
           .SetTextAlignment(alignment);

                table.AddCell(cell);
        }
        private string FormatGrandNumber(decimal? value)
        {
            if (!value.HasValue)
                return "";

            return value.Value % 1m == 0m
                ? value.Value.ToString("0")
                : value.Value.ToString("0.0");
        }
        private string FormatGrandNumber(decimal value)
        {
            return value % 1m == 0m
                ? value.ToString("0")
                : value.ToString("0.0");
        }

        public async Task<GrandReportVM> GetGrandReportByActiveYearAsync(int? examId, int? classId)
        {
            var activeYear = await _context.tbl_AcademicYear
                .FirstOrDefaultAsync(x => x.IsActive);

            if (activeYear == null)
            {
                return new GrandReportVM
                {
                    ExamId = examId,
                    ClassId = classId,
                    AcademicYearName = "No active academic year found",
                    Classes = GetClassItems(classId),
                    Exams = new List<SelectListItem>()
                };
            }

            return await GetGrandReportAsync(activeYear.AcademicYearId, examId, classId);
        }

        public async Task<byte[]> DownloadGrandReportPdfByActiveYearAsync(int examId, int? classId)
        {
            var activeYear = await _context.tbl_AcademicYear
                .FirstOrDefaultAsync(x => x.IsActive);

            if (activeYear == null)
                throw new InvalidOperationException("No active academic year found.");

            return await DownloadGrandReportPdfAsync(activeYear.AcademicYearId, examId, classId);
        }
    }
}

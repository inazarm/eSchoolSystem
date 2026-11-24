using eSchoolSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class ReportController : Controller
    {
        private readonly IResultModuleService _resultModuleService;

        public ReportController(IResultModuleService resultModuleService)
        {
            _resultModuleService = resultModuleService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? examId, int? classId)
        {
            var vm = await _resultModuleService.GetGrandReportByActiveYearAsync(examId, classId);
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadGrandReportPdf(
            int examId,
            int? classId,
            string? downloadToken = null)
        {
            var bytes = await _resultModuleService.DownloadGrandReportPdfByActiveYearAsync(examId, classId);

            if (!string.IsNullOrEmpty(downloadToken))
            {
                Response.Cookies.Append("grandDownloadReady", downloadToken, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddMinutes(1),
                    Path = "/"
                });
            }

            return File(bytes, "application/pdf", "Grand_Result_Report.pdf");
        }
        [HttpGet]
        public async Task<IActionResult> Index1(int? academicYearId, int? examId, int? classId)
        {
            var vm = await _resultModuleService.GetGrandReportAsync(
                academicYearId,
                examId,
                classId);

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadGrandReportPdf1(
            int academicYearId,
            int examId,
            int? classId,
            string? downloadToken = null)
        {
            var bytes = await _resultModuleService.DownloadGrandReportPdfAsync(
                academicYearId,
                examId,
                classId);

            if (!string.IsNullOrEmpty(downloadToken))
            {
                Response.Cookies.Append("grandDownloadReady", downloadToken, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddMinutes(1),
                    Path = "/"
                });
            }

            return File(bytes, "application/pdf", "Grand_Result_Report.pdf");
        }

        [HttpGet]
        public async Task<IActionResult> GetExamsByYear(int academicYearId, int? classId)
        {
            var exams = await _resultModuleService.GetExamsByYearAsync(academicYearId, classId);
            return Json(exams);
        }
    }
}

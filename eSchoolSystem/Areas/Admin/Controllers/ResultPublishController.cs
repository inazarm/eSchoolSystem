using eSchoolSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class ResultPublishController : BaseController
    {
        private readonly IResultModuleService _resultModuleService;

        public ResultPublishController(IResultModuleService resultModuleService)
        {
            _resultModuleService = resultModuleService;
        }

        public IActionResult Index(int? academicYearId, int? examId, int? classId)
        {
            var vm = _resultModuleService.BuildPublishVM(academicYearId, examId, classId);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Publish(int academicYearId, int examId, int? classId, bool lockResult = true)
        {
            try
            {
                _resultModuleService.PublishResult(academicYearId, examId, classId, GetCurrentUserId(), lockResult);
                TempData["Success"] = lockResult ? "Result published and locked successfully." : "Result published successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { academicYearId, examId, classId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Unpublish(int academicYearId, int examId, int? classId)
        {
            _resultModuleService.UnpublishResult(academicYearId, examId, classId, GetCurrentUserId());
            TempData["Success"] = "Result unpublished successfully.";
            return RedirectToAction(nameof(Index), new { academicYearId, examId, classId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Lock(int academicYearId, int examId, int? classId)
        {
            _resultModuleService.LockResult(academicYearId, examId, classId, GetCurrentUserId());
            TempData["Success"] = "Result locked successfully.";
            return RedirectToAction(nameof(Index), new { academicYearId, examId, classId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Unlock(int academicYearId, int examId, int? classId)
        {
            _resultModuleService.UnlockResult(academicYearId, examId, classId, GetCurrentUserId());
            TempData["Success"] = "Result unlocked successfully.";
            return RedirectToAction(nameof(Index), new { academicYearId, examId, classId });
        }

        public IActionResult GetExams(int academicYearId, int? classId)
        {
            var exams = _resultModuleService.GetExamItemsFromResultData(academicYearId, classId, null);
            return Json(exams);
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst("UserId")?.Value
                     ?? User.FindFirst("LoginId")?.Value
                     ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var userId) ? userId : 1;
        }
    }
}

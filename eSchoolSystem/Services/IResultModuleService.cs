using eSchoolSystem.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eSchoolSystem.Services
{
    public interface IResultModuleService
    {
        GradeResult GetGrade(decimal percentage);
        bool IsResultLocked(int academicYearId, int examId, int classId);
        bool IsResultPublished(int academicYearId, int examId, int? classId);
        ResultPublishVM BuildPublishVM(int? academicYearId, int? examId, int? classId);
        void PublishResult(int academicYearId, int examId, int? classId, int userId, bool lockResult);
        void UnpublishResult(int academicYearId, int examId, int? classId, int userId);
        void LockResult(int academicYearId, int examId, int? classId, int userId);
        void UnlockResult(int academicYearId, int examId, int? classId, int userId);
        List<SelectListItem> GetAcademicYearItems(int? selectedId = null);
        List<SelectListItem> GetClassItems(int? selectedId = null);
        List<SelectListItem> GetExamItemsFromResultData(int? academicYearId, int? classId, int? selectedId = null);
        List<SelectListItem> GetScheduledExamItems(int? academicYearId, int? classId, int? selectedId = null);

        Task<GrandReportVM> GetGrandReportAsync(int? academicYearId, int? examId, int? classId);

        Task<byte[]> DownloadGrandReportPdfAsync(int academicYearId, int examId, int? classId);

        //Task<List<ExamListViewModel>> GetExamsByYearAsync(int academicYearId, int? classId);
        Task<List<ExamDropdownVM>> GetExamsByYearAsync(int academicYearId, int? classId);

        Task<GrandReportVM> GetGrandReportByActiveYearAsync(int? examId, int? classId);

        Task<byte[]> DownloadGrandReportPdfByActiveYearAsync(int examId, int? classId);
    }
}

using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using eSchoolSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class AdmissionController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        private readonly IDropdownService _dropdownService;
        public AdmissionController(SMSDBContext dBContext, IDropdownService dropdownService)
        {
            _dBContext = dBContext;
            _dropdownService = dropdownService;
        }
        public async Task<IActionResult> Index()
        {
            var studentDetails = await (from adm in _dBContext.tbl_Admission
                                        join std in _dBContext.tbl_Student on adm.StudentId equals std.StudentId
                                        join cls in _dBContext.tbl_ClassLevel on adm.ClassId equals cls.ClassId
                                        join sec in _dBContext.tbl_Section on adm.SectionId equals sec.iSectionId
                                        where std.IsActive == true
                                           && adm.CurrentStatus == 1  // ← only show current active admission
                                        select new AdmissionModel()
                                        {
                                            tStudentId = adm.StudentId,
                                            RegNo = std.StudentNo,
                                            StudentName = std.FullName,
                                            ClsLevel = cls.ClassName,
                                            Section = sec.SectionName,
                                            Adm_Date = adm.AdmissionDate,
                                        }).ToListAsync();
            return View(studentDetails);
        }
        public async Task<IActionResult> NewEnrollment()
        {
            var studentDetails = await (from s in _dBContext.tbl_Student
                                        join g in _dBContext.tbl_Gaurdian
                                        on s.tGuardianId equals g.iGuardianId into std_grd
                                        from g in std_grd.DefaultIfEmpty()
                                        where s.StatusID == 1 && s.IsDeleted == false
                                        select new StudentModel()
                                        {
                                            StudentId = s.StudentId,
                                            PhotoUrl = s.PhotoUrl,
                                            FullName = s.FullName,
                                            GuardianName = g.GuardianName,
                                            GRNo = s.StudentNo,
                                            SContactNo1 = s.ContactNo1,
                                            SEmail = s.Email,
                                            StatusName = s.StatusName,
                                            IsActive = s.IsActive,
                                        }).ToListAsync();
            return View(studentDetails);
        }
        public ActionResult Create()
        {
            ViewBag.student = _dBContext.tbl_Student.Where(s => s.StatusID == 1 && s.IsDeleted == false).ToList();
            return View();
        }
        // POST: StudentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(AdmissionModel model)
        {
            using (var Transaction = _dBContext.Database.BeginTransaction())
            {
                try
                {
                    if (ModelState.IsValid)
                    {
                        string studentNo = GenerateStudentNo();
                        var student = _dBContext.tbl_Student.Find(model.tStudentId);
                        if (student != null)
                        {
                            student.IsActive = true;
                            student.StatusID = 2;
                            student.StatusName = "Enrolled";
                            student.StudentNo = studentNo;
                            Admission admission = new Admission()
                            {
                                StudentId = model.tStudentId,
                                ClassId = model.tClassId,
                                SectionId = model.tSectionId,
                                GRNumber = model.GR_Number,
                                ReceiptNo = model.Adm_Rcpt_No,
                                AdmissionDate = model.Adm_Date,
                                Remarks = model.Adm_Remarks,
                                MonthlyFee = model.MonthlyFee,
                                IsApproved = model.isApproved,
                                CurrentStatus = 1,
                                FinalRemark = model.FinalRemark,
                                CreatedDate = DateTime.UtcNow,
                                CreateBy = LoggedInUserId,
                            };
                            _dBContext.tbl_Admission.Add(admission);
                            await _dBContext.SaveChangesAsync();
                            Transaction.Commit();
                            return RedirectToAction(nameof(Index));
                        }
                        Transaction.Rollback();
                        ModelState.AddModelError(null, "Student record not found!");
                        return View(model);

                    }
                    Transaction.Rollback();
                    return View(model);
                }
                catch (Exception ex)
                {
                    Transaction.Rollback();
                    ModelState.AddModelError(null, "Exception : " + ex.Message);
                    return View(model);
                }
            }
        }

        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            var record = await (from ad in _dBContext.tbl_Admission
                                join std in _dBContext.tbl_Student
                                on ad.StudentId equals std.StudentId
                                where ad.AdmissionId == id
                                select new AdmissionModel
                                {
                                    iAdmissionId = ad.AdmissionId,
                                    tStudentId = std.StudentId,
                                    StudentName = std.FullName,
                                    tClassId = ad.ClassId,
                                    tSectionId = ad.SectionId,
                                    Adm_Rcpt_No = ad.ReceiptNo,
                                    GR_Number = ad.GRNumber,
                                    MonthlyFee = ad.MonthlyFee,
                                    Adm_Date = ad.AdmissionDate,
                                    Adm_Remarks = ad.Remarks,
                                    isApproved = ad.IsApproved
                                }).FirstOrDefaultAsync();

            if (record == null)
                return RedirectToAction("Index");

            await LoadDropdowns();
            return View(record);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(AdmissionModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var admission = await _dBContext.tbl_Admission
                .FirstOrDefaultAsync(a => a.AdmissionId == model.iAdmissionId);

            if (admission == null)
            {
                ModelState.AddModelError("", "Admission record not found.");
                await LoadDropdowns();
                return View(model);
            }

            admission.ClassId = model.tClassId;
            admission.SectionId = model.tSectionId;
            admission.ReceiptNo = model.Adm_Rcpt_No;
            admission.GRNumber = model.GR_Number;
            admission.MonthlyFee = model.MonthlyFee;
            admission.AdmissionDate = model.Adm_Date;
            admission.Remarks = model.Adm_Remarks;
            admission.IsApproved = model.isApproved;
            admission.ModifiedDate = DateTime.UtcNow;
            admission.ModifiedBy = LoggedInUserId;

            await _dBContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        public ActionResult Enrollment()
        {
            return View();
        }

        // GET: Promote
        public async Task<IActionResult> Promote(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            var academicYear = await _dBContext.tbl_AcademicYear
                .FirstOrDefaultAsync(x => x.IsActive);

            if (academicYear == null)
            {
                TempData["ErrorMessage"] = "No active academic year found.";
                return RedirectToAction("Index");
            }

            var admission = await _dBContext.tbl_Admission
                .FirstOrDefaultAsync(x =>
                    x.StudentId == id &&
                    x.CurrentStatus == 1);

            if (admission == null)
                return RedirectToAction("Index");

            var model = await GetPromotionModel(
                admission.StudentId,
                admission.AdmissionId,
                academicYear.AcademicYearId);

            await LoadDropdowns();

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Promote(PromotionModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadPromotionInfo(model);
                await LoadDropdowns();
                return View(model);
            }

            try
            {
                var existingSameYearPromotion = await _dBContext.tbl_Promotion
                    .FirstOrDefaultAsync(p =>
                        p.StudentId == model.StudentId &&
                        p.AcademicYearId == model.AcademicYearId);

                if (existingSameYearPromotion != null)
                {
                    ModelState.AddModelError("", "This student is already promoted/enrolled in the selected academic year.");

                    await LoadPromotionInfo(model);
                    await LoadDropdowns();

                    return View(model);
                }

                var currentPromotion = await _dBContext.tbl_Promotion
                    .Where(p => p.StudentId == model.StudentId && p.IsActive)
                    .OrderByDescending(p => p.PromotionId)
                    .FirstOrDefaultAsync();

                if (currentPromotion != null)
                {
                    currentPromotion.IsActive = false;
                    currentPromotion.IsPromoted = true;
                    currentPromotion.ModifiedDate = DateTime.UtcNow;
                    currentPromotion.ModifiedBy = LoggedInUserId;
                }

                var admission = await _dBContext.tbl_Admission
                    .FirstOrDefaultAsync(a => a.AdmissionId == model.AdmissionId);

                if (admission == null)
                {
                    ModelState.AddModelError("", "Admission record not found.");
                    await LoadPromotionInfo(model);
                    await LoadDropdowns();
                    return View(model);
                }

                admission.ClassId = model.NewClassId;
                admission.SectionId = model.NewSectionId;
                admission.ModifiedDate = DateTime.UtcNow;
                admission.ModifiedBy = LoggedInUserId;

                var newPromotion = new Promotion
                {
                    StudentId = model.StudentId,
                    AdmissionId = model.AdmissionId,
                    AcademicYearId = model.AcademicYearId,
                    ClassId = model.NewClassId,
                    SectionId = model.NewSectionId,
                    RollNo = model.RollNo,
                    EnrollmentDate = DateTime.UtcNow,
                    PromotionDate = model.PromotionDate,
                    EnrollmentRemark = model.Remarks,
                    IsActive = true,
                    IsPromoted = false,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = LoggedInUserId
                };

                _dBContext.tbl_Promotion.Add(newPromotion);

                await _dBContext.SaveChangesAsync();

                TempData["SuccessMessage"] = "Student promoted successfully!";
                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Promotion could not be saved. This student may already exist in the selected academic year.");
                await LoadPromotionInfo(model);
                await LoadDropdowns();

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                await LoadPromotionInfo(model);
                await LoadDropdowns();

                return View(model);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Promote1(PromotionModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            try
            {
                // Get Current Active Promotion
                var currentPromotion = await _dBContext.tbl_Promotion
                    .Where(p => p.StudentId == model.StudentId && p.IsActive)
                    .OrderByDescending(p => p.PromotionId)
                    .FirstOrDefaultAsync();

                // Deactivate Previous Promotion
                if (currentPromotion != null)
                {
                    currentPromotion.IsActive = false;
                    currentPromotion.IsPromoted = true;

                    currentPromotion.ModifiedDate = DateTime.UtcNow;
                    currentPromotion.ModifiedBy = LoggedInUserId;
                }

                // Insert New Promotion
                var newPromotion = new Promotion()
                {
                    StudentId = model.StudentId,
                    AdmissionId = model.AdmissionId,

                    AcademicYearId = model.AcademicYearId,

                    ClassId = model.NewClassId,
                    SectionId = model.NewSectionId,

                    RollNo = model.RollNo,

                    EnrollmentDate = DateTime.UtcNow,
                    PromotionDate = model.PromotionDate,

                    EnrollmentRemark = model.Remarks,

                    IsActive = true,
                    IsPromoted = false,

                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = LoggedInUserId
                };

                _dBContext.tbl_Promotion.Add(newPromotion);

                await _dBContext.SaveChangesAsync();

                TempData["SuccessMessage"] = "Student promoted successfully!";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                await LoadDropdowns();

                return View(model);
            }
        }
        // GET: Promotion History list
        public async Task<IActionResult> PromotionHistory()
        {
            var promotedStudents = await (from adm in _dBContext.tbl_Admission
                                          join std in _dBContext.tbl_Student on adm.StudentId equals std.StudentId
                                          join cls in _dBContext.tbl_ClassLevel on adm.ClassId equals cls.ClassId
                                          join sec in _dBContext.tbl_Section on adm.SectionId equals sec.iSectionId
                                          where adm.CurrentStatus == 2  // Promoted
                                          orderby adm.ModifiedDate descending
                                          select new AdmissionModel()
                                          {
                                              tStudentId = adm.StudentId,
                                              RegNo = std.StudentNo,
                                              StudentName = std.FullName,
                                              ClsLevel = cls.ClassName,
                                              Section = sec.SectionName,
                                              Adm_Date = adm.AdmissionDate,
                                          }).ToListAsync();

            return View(promotedStudents);
        }
        private string GenerateStudentNo()
        {
            //string prefix = DateTime.Now.ToString("yyMMdd"); // reset the last number when date changes
            string prefix = DateTime.Now.ToString("yy"); //reset the last number when year changes
            var ac_Starts_prefix = _dBContext.tbl_AcademicYear.FirstOrDefault(s => s.IsActive).StartDate.ToString("yyMMdd");
            var lastStudent = _dBContext.tbl_Student
                .Where(s => s.StudentNo.StartsWith(ac_Starts_prefix))
                .OrderByDescending(s => s.StudentNo)
                .FirstOrDefault();

            int nextNumber = 1;

            if (lastStudent != null)
            {
                var lastNumberPart = lastStudent.StudentNo.Split('_')[1];
                nextNumber = int.Parse(lastNumberPart) + 1;
            }

            return $"{ac_Starts_prefix}_{nextNumber.ToString("D4")}";
        }
        private async Task LoadDropdowns()
        {
            ViewBag.ClassList = await _dropdownService.GetClassDropdownAsync();
            ViewBag.SectionList = await _dropdownService.GetSectionDropdownAsync();
        }
        private async Task LoadPromotionInfo(PromotionModel model)
        {
            var info = await (
                from ad in _dBContext.tbl_Admission
                join std in _dBContext.tbl_Student on ad.StudentId equals std.StudentId
                join cls in _dBContext.tbl_ClassLevel on ad.ClassId equals cls.ClassId
                join sec in _dBContext.tbl_Section on ad.SectionId equals sec.iSectionId
                join ay in _dBContext.tbl_AcademicYear on model.AcademicYearId equals ay.AcademicYearId
                where ad.AdmissionId == model.AdmissionId
                select new
                {
                    std.FullName,
                    std.StudentNo,
                    ad.ClassId,
                    ad.SectionId,
                    CurrentClassName = cls.ClassDesc + " [" + cls.ClassName + "]",
                    CurrentSectionName = sec.SectionDesc,
                    AcademicYearName = ay.YearName,
                    ad.ReceiptNo,
                    ad.GRNumber,
                    ad.MonthlyFee,
                    ad.IsApproved
                }).FirstOrDefaultAsync();

            if (info != null)
            {
                model.StudentName = info.FullName;
                model.StudentNo = info.StudentNo;
                model.CurrentClassId = info.ClassId;
                model.CurrentSectionId = info.SectionId;
                model.CurrentClassName = info.CurrentClassName;
                model.CurrentSectionName = info.CurrentSectionName;
                model.AcademicYearName = info.AcademicYearName;
                model.ReceiptNo = info.ReceiptNo;
                model.GRNumber = info.GRNumber;
                model.MonthlyFee = info.MonthlyFee;
                model.IsApproved = info.IsApproved;
            }
        }
        private async Task<PromotionModel> GetPromotionModel(
            int studentId,
            int admissionId,
            int academicYearId)
        {
            return await (
                from ad in _dBContext.tbl_Admission
                join std in _dBContext.tbl_Student
                    on ad.StudentId equals std.StudentId
                join cls in _dBContext.tbl_ClassLevel
                    on ad.ClassId equals cls.ClassId
                join sec in _dBContext.tbl_Section
                    on ad.SectionId equals sec.iSectionId
                join ay in _dBContext.tbl_AcademicYear
                    on academicYearId equals ay.AcademicYearId
                where ad.AdmissionId == admissionId
                select new PromotionModel
                {
                    AdmissionId = ad.AdmissionId,
                    StudentId = std.StudentId,

                    StudentName = std.FullName,
                    StudentNo = std.StudentNo,

                    CurrentClassId = ad.ClassId,
                    CurrentSectionId = ad.SectionId,

                    CurrentClassName = cls.ClassDesc + " [" + cls.ClassName + "]",
                    CurrentSectionName = sec.SectionDesc,

                    ReceiptNo = ad.ReceiptNo,
                    GRNumber = ad.GRNumber,
                    MonthlyFee = ad.MonthlyFee,

                    AcademicYearId = ay.AcademicYearId,
                    AcademicYearName = ay.YearName,

                    PromotionDate = DateTime.Today,
                    IsApproved = ad.IsApproved
                })
                .FirstOrDefaultAsync();
        }
    }
}

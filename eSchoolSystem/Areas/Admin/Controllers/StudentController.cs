#region
//using eSchoolSystem.Areas.Admin.Models;
//using eSchoolSystem.Data;
//using eSchoolSystem.Models;
//using eSchoolSystem.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;

//namespace eSchoolSystem.Areas.Admin.Controllers
//{
//    [Authorize]
//    [Area("Admin")]
//    public class StudentController : BaseController
//    {
//        private readonly SMSDBContext _dBContext = null;
//        private readonly IWebHostEnvironment _webHostEnvironment = null;
//        private readonly IDropdownService _dropdownService;
//        private readonly IStudentService _studentService;
//        public StudentController(
//            SMSDBContext dBContext, 
//            IWebHostEnvironment hostEnvironment,
//            IDropdownService dropdownService,
//            IStudentService studentService)
//        {
//            _dBContext = dBContext;
//            _webHostEnvironment = hostEnvironment;
//            _dropdownService = dropdownService;
//            _studentService = studentService;
//        }
//        // GET: StudentController
//        public async Task<ActionResult> Index()
//        {
//            //LoggedInUserId;
//            //LoggedInUserName;
//            var studentDetails = await (from s in _dBContext.tbl_Student
//                                        join g in _dBContext.tbl_Gaurdian
//                                        on s.tGuardianId equals g.iGuardianId into std_grd
//                                        from g in std_grd.DefaultIfEmpty()
//                                        where !s.IsDeleted
//                                        select new StudentModel()
//                                        {
//                                            StudentId = s.StudentId,
//                                            PhotoUrl = s.PhotoUrl,
//                                            FullName = s.FullName,
//                                            GuardianName = g.GuardianName,
//                                            SContactNo1 = s.ContactNo1,
//                                            SEmail = s.Email,
//                                            StatusName = s.StatusName,
//                                            IsActive = s.IsActive,
//                                        }).OrderByDescending(s=>s.StudentId).AsNoTracking().ToListAsync();
//            return View(studentDetails);
//        }
//        // GET: StudentController/Details/5
//        public ActionResult Details(int id)
//        {
//            return View();
//        }

//        // GET: StudentController/Create
//        public ActionResult Create()
//        {
//            return View();
//        }
//        // POST: StudentController/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(StudentModel model)
//        {
//            using (var transaction = await _dBContext.Database.BeginTransactionAsync())
//            {
//                try
//                {
//                    if (!ModelState.IsValid)
//                        return View(model);

//                    var academicYear = await _dBContext.tbl_AcademicYear
//                        .FirstOrDefaultAsync(x => x.IsActive);
//                    if (academicYear == null)
//                    {
//                        ModelState.AddModelError("", "No active academic year found.");
//                        return View(model);
//                    }
//                    string studentNo = await _studentService.GenerateStudentNoAsync();
//                    string uniqueFileName = UploadedFile(model);
//                    Guardian guardian = new Guardian()
//                    {
//                        GuardianName = model.GuardianName,
//                        CNICNo = model.CNICNo,
//                        RelationWithStudent = model.RelationWithStudent,
//                        Qualification = model.Qualification,
//                        Occupation = model.Occupation,
//                        MotherQualifiction = model.MotherQualifiction,
//                        MotherOccupation = model.MotherOccupation,
//                        ContactNo = model.FContactNo,
//                        OfficeContact = model.OfficeContact,
//                        OfficeAddress = model.OfficeAddress,
//                    };
//                    await _dBContext.tbl_Gaurdian.AddAsync(guardian);
//                    await _dBContext.SaveChangesAsync();
//                    Student student = new Student()
//                    {
//                        StudentNo = studentNo,
//                        PhotoUrl = uniqueFileName,
//                        FullName = model.FullName,
//                        DOB = model.DOB,
//                        Age = model.Age,
//                        Gender = model.Gender,
//                        CurrentAddress = model.CurrentAddress,
//                        PermanentAddress = model.PermanentAddress,
//                        ContactNo1 = model.SContactNo1,
//                        ContactNo2 = model.SContactNo2,
//                        Email = model.SEmail,
//                        WhatsApp = model.SWhatsApp,
//                        LastClass = model.Last_Class,
//                        LastSchoolYear = model.Last_SchoolYear,
//                        LastClassGrade = model.Last_ClassGrade,
//                        LastSchool = model.Last_School,
//                        LastClassPercentage = model.Last_ClassPercentage,
//                        StatusID = 2,
//                        StatusName = "Enrolled",
//                        IsActive = true,
//                        CreatedBy = LoggedInUserId,
//                        tGuardianId = guardian.iGuardianId
//                    };
//                    await _dBContext.tbl_Student.AddAsync(student);
//                    await _dBContext.SaveChangesAsync();
//                    Admission admission = new Admission()
//                    {
//                        StudentId = student.StudentId,
//                        ClassId = model.tClassId,
//                        SectionId = model.tSectionId,
//                        GRNumber = model.GR_Number,
//                        ReceiptNo = model.Adm_Rcpt_No,
//                        AdmissionDate = model.Adm_Date,
//                        Remarks = model.Adm_Remarks,
//                        MonthlyFee = model.MonthlyFee,
//                        IsApproved = true,
//                        CurrentStatus = 2,
//                        FinalRemark = model.FinalRemark,
//                        CreatedDate = DateTime.UtcNow,
//                        CreateBy = LoggedInUserId,
//                    };

//                    await _dBContext.tbl_Admission.AddAsync(admission);
//                    await _dBContext.SaveChangesAsync();
//                    Promotion promotion = new Promotion()
//                    {

//                        StudentId = student.StudentId,
//                        AcademicYearId = academicYear.AcademicYearId,
//                        ClassId = model.tClassId,
//                        SectionId = model.tSectionId,
//                        AdmissionId = admission.AdmissionId,
//                        IsPromoted = true,
//                        PromotionDate = DateTime.UtcNow,
//                        CreatedBy = LoggedInUserId,
//                    };
//                    await _dBContext.tbl_Promotion.AddAsync(promotion);
//                    await _dBContext.SaveChangesAsync();
//                    await transaction.CommitAsync();

//                    return RedirectToAction(nameof(Index));
//                }
//                catch (Exception ex)
//                {
//                    await transaction.RollbackAsync();
//                    ModelState.AddModelError("", "Exception: " + ex.InnerException.Message);
//                    return View(model);
//                }
//            }
//        }

//        // GET: StudentController/Edit/5
//        public async Task<ActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }
//            var StudentModel = await (from s in _dBContext.tbl_Student
//                                      join sg in _dBContext.tbl_Gaurdian on s.tGuardianId equals sg.iGuardianId
//                                      join sa in _dBContext.tbl_Admission on s.StudentId equals sa.StudentId
//                                      where s.StudentId == id
//                                      select new StudentModel
//                                      {
//                                          StudentId = s.StudentId,
//                                          PhotoUrl = s.PhotoUrl,
//                                          FullName = s.FullName,
//                                          DOB = s.DOB,
//                                          Age = s.Age,
//                                          Gender = s.Gender,
//                                          CurrentAddress = s.CurrentAddress,
//                                          PermanentAddress = s.PermanentAddress,
//                                          SContactNo1 = s.ContactNo1,
//                                          SContactNo2 = s.ContactNo2,
//                                          SEmail = s.Email,
//                                          SWhatsApp = s.WhatsApp,
//                                          Last_Class = s.LastClass,
//                                          Last_SchoolYear = s.LastSchoolYear,
//                                          Last_ClassGrade = s.LastClassGrade,
//                                          Last_School = s.LastSchool,
//                                          Last_ClassPercentage = s.LastClassPercentage,
//                                          StatusName = s.StatusName,
//                                          IsActive = s.IsActive,
//                                          iGuardianId = sg.iGuardianId,
//                                          GuardianName = sg.GuardianName,
//                                          CNICNo = sg.CNICNo,
//                                          RelationWithStudent = sg.RelationWithStudent,
//                                          FContactNo = sg.ContactNo,
//                                          FEmail = sg.Email,
//                                          FWhatsApp = sg.WhatsApp,
//                                          tClassId = sa.ClassId,
//                                          tSectionId = sa.SectionId,
//                                          GR_Number=sa.GRNumber,
//                                          Adm_Rcpt_No = sa.ReceiptNo,
//                                          Adm_Remarks = sa.Remarks,
//                                          Adm_Date = sa.AdmissionDate,
//                                          MonthlyFee = sa.MonthlyFee,
//                                          StudentNo = s.StudentNo

//                                      }).FirstOrDefaultAsync();
//            return View(StudentModel);
//        }

//        // POST: StudentController/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<ActionResult> Edit(int id, StudentModel model)
//        {
//            using (var Transaction = _dBContext.Database.BeginTransaction())
//            {
//                try
//                {
//                    if (ModelState.IsValid)
//                    {
//                        var Student = await _dBContext.tbl_Student.FindAsync(id);
//                        var Guardian = await _dBContext.tbl_Gaurdian.FindAsync(model.iGuardianId);
//                        if (Student == null)
//                        {
//                            return View(model);
//                        }
//                        if (Guardian == null)
//                        {
//                            return View(model);
//                        }
//                        string uniqueFileName = UploadedFile(model);
//                        Guardian.GuardianName = model.GuardianName;
//                        Guardian.CNICNo = model.CNICNo;
//                        Guardian.RelationWithStudent = model.RelationWithStudent;
//                        Guardian.ContactNo = model.FContactNo;
//                        await _dBContext.SaveChangesAsync();
//                        Student.FullName = model.FullName;
//                        Student.DOB = model.DOB;
//                        Student.Age = model.Age;
//                        Student.PlaceOfBirth = model.PlaceOfBirth;
//                        Student.Gender = model.Gender;
//                        Student.CurrentAddress = model.CurrentAddress;
//                        Student.PermanentAddress = model.PermanentAddress;
//                        Student.ContactNo1 = model.SContactNo1;
//                        Student.ContactNo2 = model.SContactNo2;
//                        Student.Email = model.SEmail;
//                        Student.WhatsApp = model.SWhatsApp;
//                        Student.LastSchool = model.Last_School;
//                        Student.LastSchoolYear = model.Last_SchoolYear;
//                        Student.LastClassGrade = model.Last_ClassGrade;
//                        Student.LastClass = model.Last_Class;
//                        Student.LastClassPercentage = model.Last_ClassPercentage;
//                        Student.ModifiedDate = Convert.ToDateTime(DateTime.Now.ToShortDateString());
//                        Student.ModifiedBy = LoggedInUserId;
//                        if (model.ImageFile != null)
//                        {
//                            if (model.PhotoUrl != null)
//                            {
//                                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, FileLocation.StdProfileUploadFldr, model.PhotoUrl);
//                                System.IO.File.Delete(filePath);
//                            }
//                            Student.PhotoUrl = uniqueFileName;
//                        }
//                        _dBContext.Update(Student);
//                        await _dBContext.SaveChangesAsync();
//                        await Transaction.CommitAsync();
//                        return RedirectToAction(nameof(Index));
//                    }
//                    return View(model);
//                }
//                catch (Exception ex)
//                {
//                    await Transaction.RollbackAsync();
//                    ModelState.AddModelError("", "Exception : " + ex.Message);
//                    return View(model);
//                }
//            }
//        }

//        public ActionResult Delete(int id)
//        {
//            try
//            {
//                _dBContext.Database.ExecuteSqlRaw($"sp_DeleteStudent{id},{LoggedInUserId}");
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        private string UploadedFile(StudentModel model)
//        {
//            string uniqueFileName = null;
//            if (model.ImageFile != null)
//            {
//                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, FileLocation.StdProfileUploadFldr);
//                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.GRNo + Path.GetExtension(model.ImageFile.FileName);
//                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
//                using (var fileStream = new FileStream(filePath, FileMode.Create))
//                {
//                    model.ImageFile.CopyTo(fileStream);
//                }
//            }
//            return uniqueFileName;
//        }

//        private string GenerateStudentNo_old()
//        {
//            //string prefix = DateTime.Now.ToString("yyMMdd"); // reset the last number when date changes
//            string prefix = DateTime.Now.ToString("yy"); //reset the last number when year changes
//            var ac_Starts_prefix = _dBContext.tbl_AcademicYear.FirstOrDefault(s => s.IsActive).StartDate.ToString("yy");
//            var lastStudent = _dBContext.tbl_Student
//                .Where(s => s.StudentNo.StartsWith(ac_Starts_prefix))
//                .OrderByDescending(s => s.StudentNo)
//                .FirstOrDefault();

//            int nextNumber = 1;
//            if (lastStudent != null)
//            {
//                var lastNumberPart = lastStudent.StudentNo.Split('_')[1];
//                nextNumber = int.Parse(lastNumberPart) + 1;
//            }

//            return $"{prefix}_{nextNumber.ToString("D4")}";
//        }

//        private string GenerateStudentNo()
//        {
//            var academicYear = _dBContext.tbl_AcademicYear
//                .FirstOrDefault(x => x.IsActive);
//            string yearCode = academicYear.ShortName.ToString();   // 2526
//            string datePart = DateTime.Now.ToString("ddMMyy");      // 060326
//            string prefix = $"{yearCode}_{datePart}";
//            var lastStudent = _dBContext.tbl_Student
//                .Where(s => s.StudentNo.StartsWith(prefix))
//                .OrderByDescending(s => s.StudentNo)
//                .FirstOrDefault();

//            int nextNumber = 1;

//            if (lastStudent != null)
//            {
//                string lastSeq = lastStudent.StudentNo.Substring(prefix.Length);
//                nextNumber = int.Parse(lastSeq) + 1;
//            }

//            return $"{prefix}{nextNumber}";
//        }
//        private async Task LoadDropdowns()
//        {
//            ViewBag.ClassList = await _dropdownService.GetClassDropdownAsync();
//            ViewBag.SectionList = await _dropdownService.GetSectionDropdownAsync();
//        }
//    }
//}
#endregion
using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using eSchoolSystem.Models;
using eSchoolSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class StudentController : BaseController
    {
        private readonly SMSDBContext _dBContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDropdownService _dropdownService;
        private readonly IStudentService _studentService;

        public StudentController(
            SMSDBContext dBContext,
            IWebHostEnvironment hostEnvironment,
            IDropdownService dropdownService,
            IStudentService studentService)
        {
            _dBContext = dBContext;
            _webHostEnvironment = hostEnvironment;
            _dropdownService = dropdownService;
            _studentService = studentService;
        }

        // GET: StudentController
        public async Task<ActionResult> Index()
        {
            var studentDetails = await (from s in _dBContext.tbl_Student
                                        join g in _dBContext.tbl_Gaurdian
                                        on s.tGuardianId equals g.iGuardianId into std_grd
                                        from g in std_grd.DefaultIfEmpty()
                                        where !s.IsDeleted
                                        select new StudentModel()
                                        {
                                            StudentId = s.StudentId,
                                            PhotoUrl = s.PhotoUrl,
                                            FullName = s.FullName,
                                            GuardianName = g.GuardianName,
                                            SContactNo1 = s.ContactNo1,
                                            SEmail = s.Email,
                                            StatusName = s.StatusName,
                                            IsActive = s.IsActive,
                                        })
                                        .OrderByDescending(s => s.StudentId)
                                        .AsNoTracking()
                                        .ToListAsync();
            return View(studentDetails);
        }

        // GET: StudentController/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var student = await (from s in _dBContext.tbl_Student
                                 join g in _dBContext.tbl_Gaurdian on s.tGuardianId equals g.iGuardianId
                                 join a in _dBContext.tbl_Admission on s.StudentId equals a.StudentId
                                 join cl in _dBContext.tbl_ClassLevel on a.ClassId equals cl.ClassId
                                 join sec in _dBContext.tbl_Section on a.SectionId equals sec.iSectionId
                                 where s.StudentId == id && a.CurrentStatus == 1
                                 select new StudentModel
                                 {
                                     StudentId = s.StudentId,
                                     StudentNo = s.StudentNo,
                                     PhotoUrl = s.PhotoUrl,
                                     FullName = s.FullName,
                                     DOB = s.DOB,
                                     Age = s.Age,
                                     Gender = s.Gender,
                                     CurrentAddress = s.CurrentAddress,
                                     PermanentAddress = s.PermanentAddress,
                                     SContactNo1 = s.ContactNo1,
                                     SContactNo2 = s.ContactNo2,
                                     SEmail = s.Email,
                                     SWhatsApp = s.WhatsApp,
                                     StatusName = s.StatusName,
                                     IsActive = s.IsActive,
                                     // Guardian
                                     GuardianName = g.GuardianName,
                                     CNICNo = g.CNICNo,
                                     RelationWithStudent = g.RelationWithStudent,
                                     FContactNo = g.ContactNo,
                                     OfficeContact = g.OfficeContact,
                                     // Admission
                                     ClsLevel = cl.ClassName,
                                     Section = sec.SectionName,
                                     Adm_Date = a.AdmissionDate,
                                     MonthlyFee = a.MonthlyFee,
                                     GR_Number = a.GRNumber,
                                     Adm_Rcpt_No = a.ReceiptNo,
                                     Adm_Remarks = a.Remarks,
                                 }).FirstOrDefaultAsync();

            if (student == null) return RedirectToAction("Index");

            return View(student);
        }

        // GET: StudentController/Create
        public async Task<ActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        // POST: StudentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentModel model)
        {
            await LoadDropdowns(model.tClassId, model.tSectionId);

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var academicYear = await _dBContext.tbl_AcademicYear
                    .FirstOrDefaultAsync(x => x.IsActive);

                if (academicYear == null)
                {
                    ModelState.AddModelError("", "No active academic year found.");
                    return View(model);
                }

                string studentNo = await _studentService.GenerateStudentNoAsync();
                string uniqueFileName = UploadedFile(model);

                Guardian guardian = new Guardian()
                {
                    GuardianName = model.GuardianName,
                    CNICNo = model.CNICNo,
                    RelationWithStudent = model.RelationWithStudent,
                    Qualification = model.Qualification,
                    Occupation = model.Occupation,
                    MotherQualifiction = model.MotherQualifiction,
                    MotherOccupation = model.MotherOccupation,
                    ContactNo = model.FContactNo,
                    OfficeContact = model.OfficeContact,
                    OfficeAddress = model.OfficeAddress,
                };
                await _dBContext.tbl_Gaurdian.AddAsync(guardian);
                await _dBContext.SaveChangesAsync();

                Student student = new Student()
                {
                    StudentNo = studentNo,
                    PhotoUrl = uniqueFileName,
                    FullName = model.FullName,
                    DOB = model.DOB,
                    Age = model.Age,
                    Gender = model.Gender,
                    CurrentAddress = model.CurrentAddress,
                    PermanentAddress = model.PermanentAddress,
                    ContactNo1 = model.SContactNo1,
                    ContactNo2 = model.SContactNo2,
                    Email = model.SEmail,
                    WhatsApp = model.SWhatsApp,
                    LastClass = model.Last_Class,
                    LastSchoolYear = model.Last_SchoolYear,
                    LastClassGrade = model.Last_ClassGrade,
                    LastSchool = model.Last_School,
                    LastClassPercentage = model.Last_ClassPercentage,
                    StatusID = 2,
                    StatusName = "Enrolled",
                    IsActive = true,
                    CreatedBy = LoggedInUserId,
                    tGuardianId = guardian.iGuardianId
                };
                await _dBContext.tbl_Student.AddAsync(student);
                await _dBContext.SaveChangesAsync();

                Admission admission = new Admission()
                {
                    StudentId = student.StudentId,
                    ClassId = model.tClassId,
                    SectionId = model.tSectionId,
                    GRNumber = model.GR_Number,
                    ReceiptNo = model.Adm_Rcpt_No,
                    AdmissionDate = model.Adm_Date,
                    Remarks = model.Adm_Remarks,
                    MonthlyFee = model.MonthlyFee,
                    IsApproved = true,
                    CurrentStatus = 1,
                    FinalRemark = model.FinalRemark,
                    CreatedDate = DateTime.UtcNow,
                    CreateBy = LoggedInUserId,
                };
                await _dBContext.tbl_Admission.AddAsync(admission);
                await _dBContext.SaveChangesAsync();

                Promotion promotion = new Promotion()
                {
                    StudentId = student.StudentId,
                    AcademicYearId = academicYear.AcademicYearId,
                    ClassId = model.tClassId,
                    SectionId = model.tSectionId,
                    AdmissionId = admission.AdmissionId,
                    IsPromoted = true,
                    PromotionDate = DateTime.UtcNow,
                    CreatedBy = LoggedInUserId,
                };
                await _dBContext.tbl_Promotion.AddAsync(promotion);
                await _dBContext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError("", "Error: " + msg);
                return View(model);
            }
        }


        // GET: StudentController/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var StudentModel = await (from s in _dBContext.tbl_Student
                                      join sg in _dBContext.tbl_Gaurdian on s.tGuardianId equals sg.iGuardianId
                                      join sa in _dBContext.tbl_Admission on s.StudentId equals sa.StudentId
                                      where s.StudentId == id
                                      select new StudentModel
                                      {
                                          StudentId = s.StudentId,
                                          PhotoUrl = s.PhotoUrl,
                                          FullName = s.FullName,
                                          DOB = s.DOB,
                                          Age = s.Age,
                                          Gender = s.Gender,
                                          CurrentAddress = s.CurrentAddress,
                                          PermanentAddress = s.PermanentAddress,
                                          SContactNo1 = s.ContactNo1,
                                          SContactNo2 = s.ContactNo2,
                                          SEmail = s.Email,
                                          SWhatsApp = s.WhatsApp,
                                          Last_Class = s.LastClass,
                                          Last_SchoolYear = s.LastSchoolYear,
                                          Last_ClassGrade = s.LastClassGrade,
                                          Last_School = s.LastSchool,
                                          Last_ClassPercentage = s.LastClassPercentage,
                                          StatusName = s.StatusName,
                                          IsActive = s.IsActive,
                                          iGuardianId = sg.iGuardianId,
                                          GuardianName = sg.GuardianName,
                                          CNICNo = sg.CNICNo,
                                          RelationWithStudent = sg.RelationWithStudent,
                                          FContactNo = sg.ContactNo,
                                          FEmail = sg.Email,
                                          FWhatsApp = sg.WhatsApp,
                                          tClassId = sa.ClassId,
                                          tSectionId = sa.SectionId,
                                          GR_Number = sa.GRNumber,
                                          Adm_Rcpt_No = sa.ReceiptNo,
                                          Adm_Remarks = sa.Remarks,
                                          Adm_Date = sa.AdmissionDate,
                                          MonthlyFee = sa.MonthlyFee,
                                          StudentNo = s.StudentNo
                                      }).FirstOrDefaultAsync();

            return View(StudentModel);
        }

        // POST: StudentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, StudentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var Student = await _dBContext.tbl_Student.FindAsync(id);
                var Guardian = await _dBContext.tbl_Gaurdian.FindAsync(model.iGuardianId);

                if (Student == null || Guardian == null)
                {
                    ModelState.AddModelError("", "Record not found.");
                    return View(model);
                }

                string uniqueFileName = UploadedFile(model);

                Guardian.GuardianName = model.GuardianName;
                Guardian.CNICNo = model.CNICNo;
                Guardian.RelationWithStudent = model.RelationWithStudent;
                Guardian.ContactNo = model.FContactNo;

                Student.FullName = model.FullName;
                Student.DOB = model.DOB;
                Student.Age = model.Age;
                Student.PlaceOfBirth = model.PlaceOfBirth;
                Student.Gender = model.Gender;
                Student.CurrentAddress = model.CurrentAddress;
                Student.PermanentAddress = model.PermanentAddress;
                Student.ContactNo1 = model.SContactNo1;
                Student.ContactNo2 = model.SContactNo2;
                Student.Email = model.SEmail;
                Student.WhatsApp = model.SWhatsApp;
                Student.LastSchool = model.Last_School;
                Student.LastSchoolYear = model.Last_SchoolYear;
                Student.LastClassGrade = model.Last_ClassGrade;
                Student.LastClass = model.Last_Class;
                Student.LastClassPercentage = model.Last_ClassPercentage;
                Student.ModifiedDate = DateTime.Now;
                Student.ModifiedBy = LoggedInUserId;

                if (model.ImageFile != null)
                {
                    if (model.PhotoUrl != null)
                    {
                        string filePath = Path.Combine(
                            _webHostEnvironment.WebRootPath,
                            FileLocation.StdProfileUploadFldr,
                            model.PhotoUrl);
                        System.IO.File.Delete(filePath);
                    }
                    Student.PhotoUrl = uniqueFileName;
                }

                // Single SaveChangesAsync saves both Guardian and Student together
                await _dBContext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError("", "Error: " + msg);
                return View(model);
            }
        }
        public ActionResult Delete(int id)
        {
            try
            {
                _dBContext.Database.ExecuteSqlRaw($"sp_DeleteStudent{id},{LoggedInUserId}");
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // ─── Helpers

        private string UploadedFile(StudentModel model)
        {
            string uniqueFileName = null;
            if (model.ImageFile != null)
            {
                string uploadsFolder = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    FileLocation.StdProfileUploadFldr);
                uniqueFileName = Guid.NewGuid().ToString() + "_" +
                                 model.GRNo +
                                 Path.GetExtension(model.ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }

        // Accepts currently selected IDs so dropdowns re-select the right values
        private async Task LoadDropdowns(int selectedClassId = 0, int selectedSectionId = 0)
        {
            ViewBag.ClassList = await _dropdownService.GetClassDropdownAsync();
            ViewBag.SectionList = await _dropdownService.GetSectionDropdownAsync();
            ViewBag.SelectedClass = selectedClassId;
            ViewBag.SelectedSection = selectedSectionId;
        }
    }
}
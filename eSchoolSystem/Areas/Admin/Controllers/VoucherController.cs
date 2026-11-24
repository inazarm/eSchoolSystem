using Microsoft.AspNetCore.Mvc.Rendering;
using eSchoolSystem.Areas.Admin.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AspNetCore.Reporting;
using eSchoolSystem.Data;
using Newtonsoft.Json;
using System.Data;
using System.Linq;
using System;
using Microsoft.AspNetCore.Authorization;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class VoucherController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private string SessionKey_StdList = "StudentListForVoucher";
        public VoucherController(SMSDBContext schoolDBContext, IWebHostEnvironment webHostEnvironment)
        {
            _dBContext = schoolDBContext;
            _webHostEnvironment = webHostEnvironment;
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }
        public IActionResult Index()
        {
            try
            {
                var FeeVoucherList = _dBContext.tbl_FeeVoucher.Where(v => v.IsDeleted == false).ToList();
                return View(FeeVoucherList);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IActionResult> Studentlist()
        {
            var studentDetails = await (from adm in _dBContext.tbl_Admission
                                        join std in _dBContext.tbl_Student on adm.StudentId equals std.StudentId
                                        join cls in _dBContext.tbl_ClassLevel on adm.ClassId equals cls.ClassId
                                        join sec in _dBContext.tbl_Section on adm.SectionId equals sec.iSectionId
                                        where adm.IsApproved.Equals(true) && std.IsActive.Equals(true)
                                        select new AdmissionModel()
                                        {
                                            tStudentId = adm.StudentId,
                                            StudentName = std.FullName,
                                            RegNo = std.StudentNo,
                                            GR_Number = adm.GRNumber,
                                            ClsLevel = cls.ClassName,
                                            Section = sec.SectionName,
                                            Adm_Date = adm.AdmissionDate,
                                        }).ToListAsync();
            return View(studentDetails);
        }

        [HttpPost]
        public IActionResult Studentlist(List<int> tStudentId)
        {
            HttpContext.Session.SetString(SessionKey_StdList, JsonConvert.SerializeObject(tStudentId));
            return RedirectToAction("Create", "Voucher", new { area = "Admin" });
        }
        public IActionResult Create()
        {
            var feeTypes = _dBContext.tbl_FeeType
                .Where(type => type.FeeTypeStatus)
                .OrderBy(type => type.iFeeTypeId)
                .ToList();

            var defaultFeeType = feeTypes.FirstOrDefault(type =>
                type.TypeName != null && type.TypeName.ToLower().Contains("tuition"));

            ViewBag.FeeType = feeTypes.Select(type => new SelectListItem
            {
                Value = type.iFeeTypeId.ToString(),
                Text = type.TypeName,
                Selected = defaultFeeType != null
                    ? type.iFeeTypeId == defaultFeeType.iFeeTypeId
                    : feeTypes.Any() && type.iFeeTypeId == feeTypes.First().iFeeTypeId
            }).ToList();

            ViewBag.ClassLevels = _dBContext.tbl_ClassLevel.Where(c => c.ClassStatus).ToList();
            ViewBag.Students = _dBContext.tbl_Admission.Where(c => c.IsApproved).ToList();

            var model = new FeeVoucherModel
            {
                FeeType = defaultFeeType != null
                    ? defaultFeeType.iFeeTypeId
                    : feeTypes.Any() ? feeTypes.First().iFeeTypeId : 0,
                DueDate = DateTime.Today.AddDays(10),
                FeeMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FeeVoucherModel model)
        {
            if (model.tStudentId <= 0)
            {
                ModelState.AddModelError(nameof(model.tStudentId), "Please select a student.");
            }

            var feeType = await _dBContext.tbl_FeeType
                .FirstOrDefaultAsync(type => type.iFeeTypeId == model.FeeType && type.FeeTypeStatus);

            if (feeType == null)
            {
                ModelState.AddModelError(nameof(model.FeeType), "Please select a valid fees type.");
            }

            var hasFeeAmount = (model.AdmissionFee ?? 0) > 0
                || (model.AnnualFee ?? 0) > 0
                || (model.AdmissionTestFee ?? 0) > 0
                || model.MonthlyFee > 0
                || (model.ArrearsFee ?? 0) > 0
                || (model.PenaltyFee ?? 0) > 0
                || (model.ExamFee ?? 0) > 0
                || (model.BookStationary ?? 0) > 0
                || (model.OtherCharges ?? 0) > 0
                || model.LateFee > 0;

            if (!hasFeeAmount)
            {
                ModelState.AddModelError(string.Empty,
                    "Please enter at least one fee amount.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var admission = await _dBContext.tbl_Admission
                        .FirstOrDefaultAsync(item => item.StudentId == model.tStudentId
                            && item.IsApproved);
                    var student = await _dBContext.tbl_Student
                        .FirstOrDefaultAsync(item => item.StudentId == model.tStudentId
                            && item.IsActive && !item.IsDeleted);

                    if (admission == null || student == null)
                    {
                        ModelState.AddModelError(nameof(model.tStudentId),
                            "The selected student is not an active approved student.");
                        return ReloadCreateView(model);
                    }

                    model.GRNo = admission.GRNumber;
                    model.StudentName = student.FullName;

                    FeeVoucher newFV = new FeeVoucher();
                    newFV.StudentId = Convert.ToInt32(model.tStudentId);
                    newFV.StudentName = model.StudentName;
                    newFV.GRNo = model.GRNo;
                    newFV.Admission = model.AdmissionFee == null ? 0 : (decimal)model.AdmissionFee;
                    newFV.AdmissionTest =model.AdmissionTestFee == null ? 0 : (decimal)model.AdmissionTestFee;
                    newFV.Annual = model.AnnualFee == null ? 0 : (decimal)model.AnnualFee;
                    newFV.Monthly = model.MonthlyFee;
                    newFV.Discount = (byte)(model.Discount == null ? 0 : model.Discount);
                    newFV.Arrears = model.ArrearsFee == null ? 0 :(decimal)model.ArrearsFee;
                    newFV.Penalty = model.PenaltyFee == null ? 0 : (decimal)model.PenaltyFee;
                    newFV.Exam = model.ExamFee == null ? 0 : (decimal)model.ExamFee;
                    newFV.BookStationary = model.BookStationary == null ? 0 : (decimal)model.BookStationary;
                    newFV.Other = model.OtherCharges == null ? 0 : (decimal)model.OtherCharges;
                    newFV.LateFee =model.LateFee;
                    //newFV.Total = model.TotalFee;
                    newFV.Total = (newFV.Admission + newFV.AdmissionTest + newFV.Annual + newFV.Monthly + 
                                    newFV.Arrears + newFV.Penalty + newFV.Exam + newFV.BookStationary + newFV.Other);
                    newFV.GrandTotal = (newFV.LateFee + newFV.Total);
                    newFV.Status = "Unpaid";
                    newFV.IsPaid = false;
                    newFV.FeesMonth =Convert.ToDateTime(model.FeeMonth.ToShortDateString());
                    newFV.DueDate = Convert.ToDateTime(model.DueDate.ToShortDateString());
                    newFV.FeeType = model.FeeType;
                    newFV.CreatedOn = Convert.ToDateTime(DateTime.Now.ToShortTimeString());
                    newFV.CreatedBy = LoggedInUserId;
                    await _dBContext.tbl_FeeVoucher.AddAsync(newFV);
                    await _dBContext.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    throw;
                }

            }
            return ReloadCreateView(model);
        }

        private IActionResult ReloadCreateView(FeeVoucherModel model)
        {
            var feeTypes = _dBContext.tbl_FeeType
                .Where(type => type.FeeTypeStatus)
                .OrderBy(type => type.iFeeTypeId)
                .ToList();

            var selectedFeeType = feeTypes.FirstOrDefault(type => type.iFeeTypeId == model.FeeType);
            if (selectedFeeType == null)
            {
                selectedFeeType = feeTypes.FirstOrDefault(type =>
                    type.TypeName != null && type.TypeName.ToLower().Contains("tuition"))
                    ?? feeTypes.FirstOrDefault();
            }

            ViewBag.FeeType = feeTypes.Select(type => new SelectListItem
            {
                Value = type.iFeeTypeId.ToString(),
                Text = type.TypeName,
                Selected = selectedFeeType != null
                    ? type.iFeeTypeId == selectedFeeType.iFeeTypeId
                    : false
            }).ToList();
            ViewBag.ClassLevels = _dBContext.tbl_ClassLevel.Where(c => c.ClassStatus).ToList();
            ViewBag.Students = _dBContext.tbl_Admission.Where(c => c.IsApproved).ToList();
            return View(model);
        }


        public IActionResult Edit(int id)
        {
            var feeDetails = _dBContext.tbl_FeeVoucher.FirstOrDefault(v => v.VoucherId == id);
            if (feeDetails == null) return NotFound();
            var model = new FeeVoucherModel();
            model.iVoucherId = feeDetails.VoucherId;
            model.tStudentId = feeDetails.StudentId;
            model.StudentName = feeDetails.StudentName;
            model.GRNo = feeDetails.GRNo;
            model.AdmissionFee =(int)feeDetails.Admission;
            model.AnnualFee = (int)feeDetails.Annual;
            model.AdmissionTestFee = (int)feeDetails.AdmissionTest;
            model.MonthlyFee = (int)feeDetails.Monthly;
            model.ArrearsFee = (int)feeDetails.Arrears;
            model.PenaltyFee = (int)feeDetails.Penalty;
            model.ExamFee = (int)feeDetails.Exam;
            model.BookStationary = (int)feeDetails.BookStationary;
            model.OtherCharges = (int)feeDetails.Other;
            model.TotalFee = (int)feeDetails.Total;
            model.LateFee = (int)feeDetails.LateFee;
            model.GrandTotal = (int)feeDetails.GrandTotal;
            model.FeeMonth = feeDetails.FeesMonth;
            model.DueDate = feeDetails.DueDate;
            model.FeeType = feeDetails.FeeType;

            ViewBag.FeeType = _dBContext.tbl_FeeType.Select(type => new SelectListItem
            {
                Value = type.iFeeTypeId.ToString(),
                Text = type.TypeDesc.ToString(),
                Selected = (type.iFeeTypeId == 1)
            }).ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FeeVoucherModel model)
        {
            if (ModelState.IsValid)
            {
                var voucher = await _dBContext.tbl_FeeVoucher.FirstOrDefaultAsync(v => v.VoucherId == id);
                if (voucher == null) return NotFound();
                try
                {
                    voucher.Admission = model.AdmissionFee == null ? 0 :(decimal)model.AdmissionFee;
                    voucher.AdmissionTest = model.AdmissionTestFee == null ? 0 : (decimal)model.AdmissionTestFee;
                    voucher.Annual = model.AnnualFee == null ? 0 : (decimal)model.AnnualFee;
                    voucher.Monthly = model.MonthlyFee;
                    voucher.Arrears = model.ArrearsFee == null ? 0 : (decimal)model.ArrearsFee;
                    voucher.Penalty = model.PenaltyFee == null ? 0 : (decimal)model.PenaltyFee;
                    voucher.Exam = model.ExamFee == null ? 0 : (decimal)model.ExamFee;
                    voucher.BookStationary = model.BookStationary == null ? 0 : (decimal)model.BookStationary;
                    voucher.Other = model.OtherCharges == null ? 0 : (decimal)model.OtherCharges;
                    voucher.LateFee =model.LateFee;
                    voucher.Total =(voucher.Admission+ voucher.AdmissionTest+ voucher.Annual+ voucher.Monthly+ voucher.Arrears
                        + voucher.Penalty+ voucher.Exam+ voucher.BookStationary+ voucher.Other);
                    voucher.GrandTotal = (voucher.LateFee + voucher.Total);
                    voucher.IsPaid = false;
                    voucher.FeesMonth = model.FeeMonth;
                    voucher.DueDate = model.DueDate;
                    voucher.FeeType = model.FeeType;
                    voucher.ModifiedOn = Convert.ToDateTime(DateTime.Now.ToShortTimeString());
                    voucher.ModifiedBy = LoggedInUserId;
                    await _dBContext.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    throw;
                }

            }
            return View(model);
        }

        public IActionResult Details(int id)
        {
            var result = (from fv in _dBContext.tbl_FeeVoucher
                                join ft in _dBContext.tbl_FeeType on fv.FeeType equals ft.iFeeTypeId into feeType
                                from ft in feeType.DefaultIfEmpty()
                                join std in _dBContext.tbl_Student on fv.StudentId equals std.StudentId
                                join grd in _dBContext.tbl_Gaurdian on std.tGuardianId equals grd.iGuardianId
                                join adm in _dBContext.tbl_Admission on fv.StudentId equals adm.StudentId
                                join cl in _dBContext.tbl_ClassLevel on adm.ClassId equals cl.ClassId
                                where fv.VoucherId == id
                                select new FeeVoucherModel()
                                {
                                    iVoucherId = fv.VoucherId,
                                    tStudentId = fv.StudentId,
                                    GRNo = fv.GRNo,
                                    StudentName = fv.StudentName,
                                    FatherName = grd.GuardianName,
                                    ClassLevel = cl.ClassName,
                                    AdmissionFee = fv.Admission,
                                    AnnualFee = fv.Annual,
                                    AdmissionTestFee = fv.AdmissionTest,
                                    MonthlyFee = fv.Monthly,
                                    Discount = fv.Discount,
                                    ArrearsFee = fv.Arrears,
                                    PenaltyFee = fv.Penalty,
                                    ExamFee = fv.Exam,
                                    BookStationary = fv.BookStationary,
                                    OtherCharges = fv.Other,
                                    TotalFee = fv.Total,
                                    LateFee = fv.LateFee,
                                    GrandTotal = fv.GrandTotal,
                                    DueDate = fv.DueDate,
                                    FeeMonth = fv.FeesMonth,
                                    FeeTypeName = ft != null ? ft.TypeDesc : "",
                                    IsPaid = fv.IsPaid
                                }).FirstOrDefault();
            return View(result);
        }
        public IActionResult GetStudents(int classId)
        {
            var students = (from admission in _dBContext.tbl_Admission
                            join student in _dBContext.tbl_Student on admission.StudentId equals student.StudentId
                            where admission.ClassId == classId && student.IsActive == true
                            select new FeeVoucherModel()
                            {
                                tStudentId = student.StudentId,
                                StudentName = student.FullName,
                                GRNo = admission.GRNumber,
                                MonthlyFee = admission.MonthlyFee
                            }).ToList();
            return Json(students);
        }
        public IActionResult GetMonthlyFee(int sId)
        {
            var fees = _dBContext.tbl_Admission.FirstOrDefault(s => s.StudentId == sId);
            return Json(fees);
        }
        public IActionResult GetStudentsForClass(int classId)
        {
            var query = (from admission in _dBContext.tbl_Admission
                         join student in _dBContext.tbl_Student on admission.StudentId equals student.StudentId
                         where admission.ClassId == classId && student.IsActive == true
                         select new FeeVoucherModel()
                         {
                             tStudentId = student.StudentId,
                             StudentName = student.FullName,
                             GRNo = admission.GRNumber,
                             MonthlyFee = admission.MonthlyFee
                         }).ToList();
            var students = _dBContext.tbl_Admission.Where(c => c.ClassId == classId).ToList();
            return PartialView("_StudentList", query);
        }
        public IActionResult PrintVoucher(int id)
        {
            try
            {
                var feeDetails = _dBContext.tbl_FeeVoucher.FirstOrDefault(v => v.VoucherId == id);
                if (feeDetails == null) return NotFound();
                string mimetype = "";
                int extension = 1;
                using var dt = StdFee_Details(feeDetails);
                //const string reportPath = "rpt_FeesVoucher.rdlc";
                const string reportPath = "studentChallan.rdlc";
                const string schoolName = "THE SCHOLARS INSTITUTE";
                var report = new LocalReport($"{_webHostEnvironment.WebRootPath}\\Reports\\{reportPath}");
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("prm_SchoolName", schoolName);
                report.AddDataSource("ds_FeesVoucher", dt);
                var result = report.Execute(RenderType.Pdf, extension, parameters, mimetype);
                return File(result.MainStream, "application/pdf");
            }
            catch (Exception ex)
            {
                //ViewBag.exception = "Exception:" + ex.Message;
                return File(ex.Message, "application/pdf");
            }

        }

        private DataTable StdFee_Details(FeeVoucher voucherDetails)
        {
            var dt = new DataTable();
            dt.Columns.Add("iVoucherId", typeof(int));
            dt.Columns.Add("tStudentId", typeof(int));
            dt.Columns.Add("StudentName", typeof(string));
            dt.Columns.Add("FatherName", typeof(string));
            dt.Columns.Add("GRNo", typeof(string));
            dt.Columns.Add("AdmissionFee", typeof(decimal));
            dt.Columns.Add("AnnualFee", typeof(decimal));
            dt.Columns.Add("AdmissionTestFee", typeof(decimal));
            dt.Columns.Add("MonthlyFee", typeof(decimal));
            dt.Columns.Add("Discount", typeof(byte));
            dt.Columns.Add("ArrearsFee", typeof(decimal));
            dt.Columns.Add("PenaltyFee", typeof(decimal));
            dt.Columns.Add("ExamFee", typeof(decimal));
            dt.Columns.Add("BookStationary", typeof(decimal));
            dt.Columns.Add("OtherCharges", typeof(decimal));
            dt.Columns.Add("TotalFee", typeof(decimal));
            dt.Columns.Add("LateFee", typeof(decimal));
            dt.Columns.Add("GrandTotal", typeof(decimal));
            dt.Columns.Add("DueDate", typeof(DateTime));
            dt.Columns.Add("FeeMonth", typeof(DateTime));
            dt.Columns.Add("FeeType", typeof(int));
            DataRow row = dt.NewRow();
            row["iVoucherId"] = voucherDetails.VoucherId;
            row["tStudentId"] = voucherDetails.StudentId;
            row["StudentName"] = voucherDetails.StudentName;
            row["FatherName"] = voucherDetails.StudentName;
            row["GRNo"] = voucherDetails.GRNo;
            row["AdmissionFee"] = voucherDetails.Admission;
            row["AnnualFee"] = voucherDetails.Annual;
            row["AdmissionTestFee"] = voucherDetails.AdmissionTest;
            row["MonthlyFee"] = voucherDetails.Monthly;
            row["Discount"] = voucherDetails.Discount;
            row["ArrearsFee"] = voucherDetails.Arrears;
            row["PenaltyFee"] = voucherDetails.Penalty;
            row["ExamFee"] = voucherDetails.Exam;
            row["BookStationary"] = voucherDetails.BookStationary;
            row["OtherCharges"] = voucherDetails.Other;
            row["TotalFee"] = voucherDetails.Total;
            row["LateFee"] = voucherDetails.LateFee;
            row["GrandTotal"] = voucherDetails.GrandTotal;
            row["DueDate"] = voucherDetails.DueDate;
            row["FeeMonth"] = voucherDetails.FeesMonth;
            row["FeeType"] = voucherDetails.FeeType;
            dt.Rows.Add(row);
            return dt;
        }

        private DataTable FillDataTable(FeeVoucher voucherDetails)
        {
            var dt = new DataTable
            {
                Columns =
                {
                    {"iVoucherId", typeof(int) },
                    { "tStudentId", typeof(int)},
                    {"StudentName", typeof(string) },
                    { "GRNo", typeof(string)},
                    {"AdmissionFee", typeof(decimal) },
                    { "AnnualFee", typeof(decimal)},
                    {"AdmissionTestFee", typeof(decimal) },
                    { "MonthlyFee", typeof(decimal)},
                    { "Discount", typeof(byte)},
                    { "ArrearsFee", typeof(decimal)},
                    { "PenaltyFee", typeof(decimal)},
                    { "ExamFee", typeof(decimal)},
                    { "BookStationary", typeof(decimal)},
                    { "TotalFee", typeof(decimal)},
                    {"LateFee", typeof(decimal) },
                    { "GrandTotal", typeof(decimal)},
                    { "DueDate", typeof(DateTime)},
                    { "FeeMonth", typeof(DateTime)},
                    {"FeeType", typeof(int) },
            }
            };
            var dr = dt.NewRow();
            dr["iVoucherId"] = voucherDetails.VoucherId;
            dr["tStudentId"] = voucherDetails.StudentId;
            dr["StudentName"] = voucherDetails.StudentName;
            dr["GRNo"] = voucherDetails.GRNo;
            dr["AdmissionFee"] = voucherDetails.Admission;
            dr["AnnualFee"] = voucherDetails.Annual;
            dr["AdmissionTestFee"] = voucherDetails.AdmissionTest;
            dr["MonthlyFee"] = voucherDetails.Monthly;
            dr["Discount"] = voucherDetails.Discount;
            dr["ArrearsFee"] = voucherDetails.Arrears;
            dr["PenaltyFee"] = voucherDetails.Penalty;
            dr["ExamFee"] = voucherDetails.Exam;
            dr["BookStationary"] = voucherDetails.BookStationary;
            dr["OtherCharges"] = voucherDetails.Other;
            dr["TotalFee"] = voucherDetails.Total;
            dr["LateFee"] = voucherDetails.LateFee;
            dr["GrandTotal"] = voucherDetails.GrandTotal;
            dr["DueDate"] = voucherDetails.DueDate;
            dr["FeeMonth"] = voucherDetails.FeesMonth;
            dr["FeeType"] = voucherDetails.FeeType;
            dt.Rows.Add(dr);

            return dt;
        }
        private DataTable VocherDetails(FeeVoucher feeVoucher)
        {
            try
            {
                var dt = new DataTable();
                dt.Columns.Add("iVoucherId");
                dt.Columns.Add("tStudentId");
                dt.Columns.Add("StudentName");
                dt.Columns.Add("GRNo");
                DataRow row;
                row = dt.NewRow();
                row["iVoucherId"] = feeVoucher.VoucherId;
                row["tStudentId"] = feeVoucher.StudentId;
                row["StudentName"] = feeVoucher.StudentName;
                row["GRNo"] = feeVoucher.GRNo;
                dt.Rows.Add(row);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}

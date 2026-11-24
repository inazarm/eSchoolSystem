using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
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
    public class FeesController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public FeesController(SMSDBContext schoolDBContext, IWebHostEnvironment webHostEnvironment)
        {
            _dBContext = schoolDBContext;
            _webHostEnvironment = webHostEnvironment;
        }
       
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Voucher", new { area = "Admin" });
        }
        //public IQueryable<PostVoucherModel> GetPaidVouchers()
        //{
        //    var paidVoucherList = _dBContext.tbl_FeeVoucher
        //        .Where(fv => fv.isPaid == true)
        //        .Include(fp => fp.feesPayment)
        //        .Where(r => r.feesPayment.tVoucherId == r.iVoucherId)
        //        .Select(q => new PostVoucherModel()
        //        {
        //            tVoucherId = q.iVoucherId,
        //            tStudentId = q.tStudentId,
        //            GRNo = q.GRNo,
        //            StudentName = q.StudentName,
        //            TotalFee = q.Total,
        //            GrandTotal = q.GrandTotal,
        //            DueDate = q.DueDate,
        //            FeeMonth = q.FeesMonth,
        //            Arrears = q.feesPayment.Arrears,
        //            PaymentDate = q.feesPayment.PaymentDate,
        //            PaymentReceived = q.feesPayment.PaymentReceived,
        //            Status = q.isPaid
        //        });

        //    return paidVoucherList.AsQueryable();
        //}

        public ActionResult FeeReceivingList()
        {
            return RedirectToAction("Index", "Voucher", new { area = "Admin" });
        }

        public ActionResult PostVoucher()
        {
            return View();
        }
        public async Task<IActionResult>Details(int id)
        {
            try
            {
                var result = await(from fv in _dBContext.tbl_FeeVoucher
                                   join ft in _dBContext.tbl_FeeType on fv.FeeType equals ft.iFeeTypeId into feeType
                                   from ft in feeType.DefaultIfEmpty()
                                   join std in _dBContext.tbl_Student on fv.StudentId equals std.StudentId
                                   join grd in _dBContext.tbl_Gaurdian on std.tGuardianId equals grd.iGuardianId
                                   join adm in _dBContext.tbl_Admission on fv.StudentId equals adm.StudentId
                                   join cl in _dBContext.tbl_ClassLevel on adm.ClassId equals cl.ClassId
                                   where fv.VoucherId == id
                                   select new PostVoucherModel()
                                   {
                                       tVoucherId = fv.VoucherId,
                                       tStudentId = fv.StudentId,
                                       GRNo = fv.GRNo,
                                       StudentName = fv.StudentName,
                                       FatherName = grd.GuardianName,
                                       ClassLevel = cl.ClassName,
                                       Arrears = fv.Arrears,
                                       TotalFee = fv.Total,
                                       GrandTotal = fv.GrandTotal,
                                       DueDate = fv.DueDate,
                                       FeeMonth = fv.FeesMonth,
                                   }).FirstOrDefaultAsync();
                return View(result);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}

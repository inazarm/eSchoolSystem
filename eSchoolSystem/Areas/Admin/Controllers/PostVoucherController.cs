using eSchoolSystem.Areas.Admin.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using eSchoolSystem.Data;
using System.Linq;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class PostVoucherController : BaseController
    {
        private readonly SMSDBContext _dBContext = null;
        public PostVoucherController(SMSDBContext schoolDBContext)
        {
            _dBContext = schoolDBContext;
        }
        // GET: PostVoucherController
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Voucher", new { area = "Admin" });
        }

        // GET: PostVoucherController/Details/5
        public ActionResult Details(int id)
        {
            
            return View();
        }

        // GET: PostVoucherController/Create
        public ActionResult Create(int id)
        {
            var vdetails = _dBContext.tbl_FeeVoucher
                .FirstOrDefault(voucher => voucher.VoucherId == id && !voucher.IsDeleted && !voucher.IsPaid);
            if (vdetails == null)
            {
                return NotFound();
            }

            PostVoucherModel feePayment = new PostVoucherModel();
            feePayment.tVoucherId = vdetails.VoucherId;
            feePayment.tStudentId = vdetails.StudentId;
            feePayment.StudentName = vdetails.StudentName;
            feePayment.GRNo = vdetails.GRNo;
            feePayment.TotalFee =(int)vdetails.Total;
            feePayment.GrandTotal =(int)vdetails.GrandTotal;
            feePayment.FeeMonth = vdetails.FeesMonth;
            feePayment.DueDate =vdetails.DueDate;
            feePayment.PaymentDate =Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd"));
            return PartialView(feePayment);
        }

        // POST: PostVoucherController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(PostVoucherModel model, int id)
        {
            if (model.PaymentReceived.GetValueOrDefault() <= 0)
            {
                ModelState.AddModelError(nameof(model.PaymentReceived), "Payment amount must be greater than zero.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var voucher = await _dBContext.tbl_FeeVoucher
                .FirstOrDefaultAsync(item => item.VoucherId == id && !item.IsDeleted && !item.IsPaid);
            if (voucher == null)
            {
                return NotFound();
            }

            voucher.ModifiedOn = DateTime.Today;
            voucher.ModifiedBy = LoggedInUserId;
            voucher.Status = "Paid";
            voucher.IsPaid = true;
            voucher.Remarks = model.PaymentRemarks ?? "Paid";

            var payment = new FeesPayment
            {
                VoucherId = id,
                StudentId = voucher.StudentId,
                PaymentDate = model.PaymentDate.Value,
                PaymentReceived = model.PaymentReceived.Value,
                PaymentRemarks = voucher.Remarks,
                Arrears = model.Arrears.GetValueOrDefault(),
                CaryForword = model.Arrears.GetValueOrDefault(),
                Status = true,
                CreatedOn = DateTime.Now,
                CreatedBy = LoggedInUserId
            };

            await _dBContext.tbl_FeesPayment.AddAsync(payment);
            await _dBContext.SaveChangesAsync();
            return RedirectToAction("Index", "Voucher", new { area = "Admin" });
        }

        // GET: PostVoucherController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PostVoucherController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PostVoucherController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PostVoucherController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

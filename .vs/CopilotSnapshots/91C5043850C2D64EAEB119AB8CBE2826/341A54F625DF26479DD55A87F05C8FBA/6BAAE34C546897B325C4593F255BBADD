using eSchoolSystem.Areas.Admin.Models;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class DashboardController : BaseController
    {
        private readonly SMSDBContext _dbContext;

        public DashboardController(SMSDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var nextMonthStart = monthStart.AddMonths(1);

            var model = new DashboardViewModel
            {
                ActiveStudents = await _dbContext.tbl_Student
                    .CountAsync(student => student.IsActive && !student.IsDeleted),
                ActiveTeachers = await _dbContext.tbl_Teacher
                    .CountAsync(teacher => teacher.Status && !teacher.isDeleted),
                ActiveClasses = await _dbContext.tbl_ClassLevel
                    .CountAsync(classLevel => classLevel.ClassStatus),
                AdmissionsThisMonth = await _dbContext.tbl_Admission
                    .CountAsync(admission => admission.IsApproved
                        && admission.AdmissionDate >= monthStart
                        && admission.AdmissionDate < nextMonthStart),
                FeesCollectedThisMonth = await _dbContext.tbl_FeesPayment
                    .Where(payment => payment.Status
                        && payment.PaymentDate >= monthStart
                        && payment.PaymentDate < nextMonthStart)
                    .SumAsync(payment => (decimal?)payment.PaymentReceived) ?? 0m,
                OutstandingFees = await _dbContext.tbl_FeeVoucher
                    .Where(voucher => !voucher.IsDeleted && !voucher.IsPaid)
                    .SumAsync(voucher => (decimal?)voucher.GrandTotal) ?? 0m,
                CurrentMonth = now.ToString("MMMM yyyy")
            };

            ViewBag.UserName = LoggedInUserName;
            ViewBag.UserId = LoggedInUserId;
            return View(model);
        }
    }
}

using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Components
{
    public class TotalStdNoViewComponent:ViewComponent
    {
        private readonly SMSDBContext _context = null;
        public TotalStdNoViewComponent(SMSDBContext context)
        {
            _context= context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.TotalStdNo = await _context.tbl_Student.Where(s => s.IsDeleted == false).CountAsync();
            return View();
        }
    }
}

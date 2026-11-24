using System.Linq;
using System.Threading.Tasks;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eSchoolSystem.Components
{
    // ClassLevelListViewComponent.cs
    namespace eSchoolSystem.Components
    {
        public class ClassLevelListViewComponent : ViewComponent
        {
            private readonly SMSDBContext _context;
            public ClassLevelListViewComponent(SMSDBContext context)
            {
                _context = context;
            }

            // selectedValue defaults to 0 — existing calls with no argument still work
            public async Task<IViewComponentResult> InvokeAsync(int selectedValue = 0)
            {
                var classRoomList = await _context.tbl_ClassLevel
                    .Where(s => s.ClassStatus == true)
                    .ToListAsync();

                ViewBag.SelectedValue = selectedValue;
                return View(classRoomList);
            }
        }
    }
}

using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Components
{
    public class CoursesListViewComponent: ViewComponent
    {
        private readonly SMSDBContext _context = null;
        public CoursesListViewComponent(SMSDBContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var courseList = await _context.tbl_Courses.Where(s => s.CourseStatus == true && s.IsDeleted==false).ToListAsync();
            return View(courseList);
        }
    }
}

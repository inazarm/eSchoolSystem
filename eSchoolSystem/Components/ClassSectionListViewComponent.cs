using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

// ClassSectionListViewComponent.cs
namespace eSchoolSystem.Components
{
    public class ClassSectionListViewComponent : ViewComponent
    {
        private readonly SMSDBContext _context;
        public ClassSectionListViewComponent(SMSDBContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int selectedValue = 0)
        {
            var classSectionList = await _context.tbl_Section
                .Where(s => s.SectionStatus == true)
                .ToListAsync();

            ViewBag.SelectedValue = selectedValue;
            return View(classSectionList);
        }
    }
}
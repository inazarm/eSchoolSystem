
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Services
{
    public class DropdownService : IDropdownService
    {
        private readonly SMSDBContext _context;
        public DropdownService(SMSDBContext context)
        {
            _context= context;
        }

        public async Task<List<SelectListItem>> GetClassDropdownAsync()
        {
            return await _context.tbl_ClassLevel
              .Where(s => s.ClassStatus)
             .Select(i => new SelectListItem
             {
                 Value = i.ClassId.ToString(),
                 Text = i.ClassName + " (" + i.ClassDesc + ")"
             }).ToListAsync();
        }

        public async Task<List<SelectListItem>> GetSectionDropdownAsync()
        {
            return await _context.tbl_Section
             .Where(s => s.SectionStatus)
             .Select(i => new SelectListItem
             {
                 Value = i.iSectionId.ToString(),
                 Text = i.SectionName + " (" + i.SectionDesc + ")"
             }).ToListAsync();
        }
    }
}

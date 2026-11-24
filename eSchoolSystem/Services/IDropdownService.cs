using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eSchoolSystem.Services
{
    public interface IDropdownService
    {
        Task<List<SelectListItem>> GetClassDropdownAsync();
        Task<List<SelectListItem>> GetSectionDropdownAsync();
    }
}

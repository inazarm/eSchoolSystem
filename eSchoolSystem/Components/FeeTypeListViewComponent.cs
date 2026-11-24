using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eSchoolSystem.Components
{
    public class FeeTypeListViewComponent:ViewComponent
    {

        private readonly SMSDBContext _context = null;
        public FeeTypeListViewComponent(SMSDBContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var feeTypeList=await _context.tbl_FeeType.Where(f =>f.FeeTypeStatus  == true).ToListAsync();
            return View(feeTypeList);
        }
    }
}

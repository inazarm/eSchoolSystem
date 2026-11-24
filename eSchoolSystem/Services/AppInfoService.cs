using eSchoolSystem.Data;
using System.Linq;

namespace eSchoolSystem.Services
{
    public class AppInfoService
    {
        private readonly SMSDBContext _context;
        public AppInfoService(SMSDBContext context)
        {
            _context = context;
        }
        public string GetAppName()
        {
            return _context.tbl_Application
                .Where(x => x.IsActive)
                .Select(x => x.FullName)
                .FirstOrDefault()?.ToUpper();
        }
    }
}

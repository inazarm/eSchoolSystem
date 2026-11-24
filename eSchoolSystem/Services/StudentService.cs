using eSchoolSystem.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly SMSDBContext _context;
        public StudentService(SMSDBContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateStudentNoAsync()
        {
            var academicYear = await _context.tbl_AcademicYear
        .FirstOrDefaultAsync(x => x.IsActive);

            string yearCode = academicYear.ShortName.ToString(); // 2526
            string datePart = DateTime.Now.ToString("ddMMyy");    // 080326
            string prefix = $"{yearCode}_{datePart}";
            var lastStudent = await _context.tbl_Student
                .Where(s => s.StudentNo.StartsWith(prefix))
                .OrderByDescending(s => s.StudentNo)
                .FirstOrDefaultAsync();
            int nextNumber = 1;
            if (lastStudent != null)
            {
                string lastSeq = lastStudent.StudentNo.Substring(prefix.Length);
                nextNumber = int.Parse(lastSeq) + 1;
            }
            return $"{prefix}{nextNumber}";
        }

        //public async Task<string> GenerateStudentNoAsync()
        //{
        //    var academicYear = await _context.tbl_AcademicYear
        //    .Where(a => a.IsActive)
        //    .Select(a => a.StartDate)
        //    .FirstOrDefaultAsync();

        //    if (academicYear == default)
        //        throw new Exception("No active academic year found.");

        //    string prefix = academicYear.ToString("yyMMdd");

        //    var lastStudent = await _context.tbl_Student
        //        .Where(s => s.StudentNo.StartsWith(prefix + "_"))
        //        .OrderByDescending(s => s.StudentNo)
        //        .FirstOrDefaultAsync();

        //    int nextNumber = 1;

        //    if (lastStudent != null)
        //    {
        //        var lastNumberPart = lastStudent.StudentNo.Split('_')[1];
        //        nextNumber = int.Parse(lastNumberPart) + 1;
        //    }

        //    return $"{prefix}_{nextNumber:D4}";
        //}

    }
}

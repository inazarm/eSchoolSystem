using System.Threading.Tasks;

namespace eSchoolSystem.Services
{
    public interface IStudentService
    {
        Task<string> GenerateStudentNoAsync();

    }
}

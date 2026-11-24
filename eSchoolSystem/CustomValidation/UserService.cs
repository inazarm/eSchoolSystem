using Microsoft.AspNetCore.DataProtection;

namespace eSchoolSystem.CustomValidation
{
    public class UserService
    {
        private readonly IDataProtector _protector;

        public UserService(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector("password_encryption");
        }

        public string EncryptPassword(string password)
        {
            return _protector.Protect(password);
        }
        public string DecryptPassword(string encryptedPassword)
        {
            return _protector.Unprotect(encryptedPassword);
        }
    }
}

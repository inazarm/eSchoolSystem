namespace eSchoolSystem.CustomValidation
{
    public class BooleanExtensions
    {
        public static string ToYesNoString(bool value)
    {
        return value ? "Yes" : "No";
    }
    }
}

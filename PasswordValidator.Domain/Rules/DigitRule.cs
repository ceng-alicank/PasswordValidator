using PasswordValidator.Domain.Interfaces;

namespace PasswordValidator.Domain.Rules
{
    public class DigitRule : IPasswordRule
    {
        public string? Validate(string password)
        {
            if (!password.Any(char.IsDigit))
                return "En az bir rakam olmalıdır.";

            return null;
        }
    }
}

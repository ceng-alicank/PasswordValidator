using PasswordValidator.Domain.Interfaces;

namespace PasswordValidator.Domain.Rules
{
    public class SpecialCharRule : IPasswordRule
    {
        public string? Validate(string password)
        {
            if (!password.Any(ch => "!@#$%".Contains(ch)))
                return "En az bir özel karakter olmalıdır.";

            return null;
        }
    }
}

using PasswordValidator.Domain.Interfaces;

namespace PasswordValidator.Domain.Rules
{
    public class UppercaseRule : IPasswordRule
    {
        public string? Validate(string password)
        {
            if (!password.Any(char.IsUpper))
                return "En az bir büyük harf olmalıdır.";

            return null;
        }
    }
}

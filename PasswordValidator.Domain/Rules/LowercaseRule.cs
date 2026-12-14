using PasswordValidator.Domain.Interfaces;

namespace PasswordValidator.Domain.Rules
{
    public class LowercaseRule : IPasswordRule
    {
        public string? Validate(string password)
        {
            if (!password.Any(char.IsLower))
                return "En az bir küçük harf olmalıdır.";

            return null;
        }
    }
}

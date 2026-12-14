
using PasswordValidator.Domain.Interfaces;

namespace PasswordValidator.Domain.Rules;

public class MinLengthRule : IPasswordRule
{
    public string? Validate(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return "Şifre boş olamaz.";

        if (password.Length < 8)
            return "Şifre en az 8 karakter olmalıdır.";

        return null;
    }
}

namespace PasswordValidator.Domain.Interfaces;

public interface IPasswordRule
{
    string? Validate(string password);
}

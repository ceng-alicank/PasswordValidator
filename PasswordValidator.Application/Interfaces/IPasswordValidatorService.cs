using PasswordValidator.Domain.Entities;

namespace PasswordValidator.Application.Interfaces
{
    public interface IPasswordValidatorService
    {
        PasswordRuleResult Validate(string? password);
    }
}

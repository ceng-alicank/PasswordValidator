using FluentValidation;
using PasswordValidator.Application.DTOs;

namespace PasswordValidator.Application.Validators
{
    public class PasswordRequestValidator : AbstractValidator<PasswordRequest>
    {
        public PasswordRequestValidator()
        {
            RuleFor(x => x.Password)
                .Must(p => !string.IsNullOrWhiteSpace(p)).WithMessage("Şifre boş olamaz.")
                .MaximumLength(1024).WithMessage("Şifre en fazla 1024 karakter olmalıdır.");
        }
    }
}

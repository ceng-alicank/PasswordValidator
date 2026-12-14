using PasswordValidator.Application.Interfaces;
using PasswordValidator.Domain.Entities;
using PasswordValidator.Domain.Interfaces;

namespace PasswordValidator.Application.Services
{
    public class PasswordValidatorService : IPasswordValidatorService
    {
        private readonly IEnumerable<IPasswordRule> _rules;
        private readonly ILogService _log;

        public PasswordValidatorService(IEnumerable<IPasswordRule> rules, ILogService log)
        {
            _rules = rules;
            _log = log;
        }
        public PasswordRuleResult Validate(string? password)
        {
            var result = new PasswordRuleResult();
            if (string.IsNullOrWhiteSpace(password))
            {
                result.Errors.Add("Şifre boş olamaz.");
                return result;
            }

            var rules = _rules.ToList();
            if (rules.Count == 0)
                throw new InvalidOperationException("No password rules configured.");

            foreach (var rule in rules)
            {
                var error = rule.Validate(password);
                if (!string.IsNullOrEmpty(error))
                {
                    result.Errors.Add(error);
                    _log.LogWarning(error);
                }
            }
            result.IsValid = result.Errors.Count == 0;
            result.Score = (rules.Count - result.Errors.Count) * 100 / rules.Count;
            if (result.IsValid)
                _log.LogInfo("Password validation successful.");
            return result;
        }
    }
}

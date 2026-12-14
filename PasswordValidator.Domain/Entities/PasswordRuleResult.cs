namespace PasswordValidator.Domain.Entities;

public class PasswordRuleResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public int Score { get; set; }

}

using FluentAssertions;
using PasswordValidator.Domain.Rules;

namespace PasswordValidator.Tests.Rules
{
    [TestFixture]
    public class DigitRuleTests
    {
        private DigitRule _rule = null!;

        [SetUp]
        public void Setup()
        {
            _rule = new DigitRule();
        }

        [Test]
        public void ShouldReturnErrorWhenNo_Digit()
        {
            var result = _rule.Validate("Password");

            result.Should().Be("En az bir rakam olmalıdır.");
        }

        [Test]
        public void ShouldReturnNullWhenContains_Digit()
        {
            var result = _rule.Validate("123Password123");

            result.Should().BeNull();
        }
    }
}

using FluentAssertions;
using PasswordValidator.Domain.Rules;

namespace PasswordValidator.Tests.Rules
{
    [TestFixture]
    public class MinLengthRuleTests
    {
        private MinLengthRule _rule = null!;

        [SetUp]
        public void Setup()
        {
            _rule = new MinLengthRule();
        }

        [Test]
        public void Should_Return_Error_When_Length_Less_Than_8()
        {
            var result = _rule.Validate("abcdef");

            result.Should().Be("Şifre en az 8 karakter olmalıdır.");
        }

        [Test]
        public void Should_Return_Null_When_Valid()
        {
            var result = _rule.Validate("123Password123");

            result.Should().BeNull();
        }
    }
}

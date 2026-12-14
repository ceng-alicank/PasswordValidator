using FluentAssertions;
using PasswordValidator.Domain.Rules;

namespace PasswordValidator.Tests.Rules
{
    [TestFixture]
    public class UppercaseRuleTests
    {
        private UppercaseRule _rule = null!;

        [SetUp]
        public void Setup()
        {
            _rule = new UppercaseRule();
        }

        [Test]
        public void ShouldReturnErrorWhenNoUppercase()
        {
            var result = _rule.Validate("123password123");

            result.Should().Be("En az bir büyük harf olmalıdır.");
        }

        [Test]
        public void ShouldReturnNullWhenContainsUppercase()
        {
            var result = _rule.Validate("123Password123");

            result.Should().BeNull();
        }
    }
}


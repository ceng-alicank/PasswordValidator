using FluentAssertions;
using PasswordValidator.Domain.Rules;

namespace PasswordValidator.Tests.Rules
{
    [TestFixture]
    public class LowercaseRuleTests
    {
        private LowercaseRule _rule = null!;

        [SetUp]
        public void Setup()
        {
            _rule = new LowercaseRule();
        }

        [Test]
        public void ShouldReturnErrorWhenNoLowercase()
        {
            var result = _rule.Validate("123PASSWORD123");

            result.Should().Be("En az bir küçük harf olmalıdır.");
        }

        [Test]
        public void ShouldReturnNullWhenContainsLowercase()
        {
            var result = _rule.Validate("123Password123");

            result.Should().BeNull();
        }
    }
}

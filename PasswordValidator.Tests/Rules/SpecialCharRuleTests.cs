using FluentAssertions;
using PasswordValidator.Domain.Rules;

namespace PasswordValidator.Tests.Rules
{
    [TestFixture]
    public class SpecialCharRuleTests
    {
        private SpecialCharRule _rule = null!;

        [SetUp]
        public void Setup()
        {
            _rule = new SpecialCharRule();
        }

        [Test]
        public void ShouldReturnErrorWhenNoSpecialCharacter()
        {
            var result = _rule.Validate("Password123");

            result.Should().Be("En az bir özel karakter olmalıdır.");
        }

        [Test]
        public void ShouldReturnNullWhenContainsSpecialCharacter()
        {
            var result = _rule.Validate("Password123!");

            result.Should().BeNull();
        }
    }
}

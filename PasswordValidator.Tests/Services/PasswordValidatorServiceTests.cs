using FluentAssertions;
using Moq;
using PasswordValidator.Application.Interfaces;
using PasswordValidator.Application.Services;
using PasswordValidator.Domain.Rules;
using PasswordValidator.Domain.Interfaces;

namespace PasswordValidator.Tests.Services
{
    [TestFixture]
    public class PasswordValidatorServiceTests
    {
        private PasswordValidatorService _service = null!;
        private Mock<ILogService> _logMock = null!;
        private Mock<IPasswordRule> _rule1Mock = null!;
        private Mock<IPasswordRule> _rule2Mock = null!;
        [SetUp]
        public void Setup()
        {
            _logMock = new Mock<ILogService>();

            _rule1Mock = new Mock<IPasswordRule>();
            _rule2Mock = new Mock<IPasswordRule>();

            var rules = new List<IPasswordRule>
        {
            _rule1Mock.Object,
            _rule2Mock.Object
        };

            _service = new PasswordValidatorService(rules, _logMock.Object);
        }


        [TestCase("123Password123!", 100)]
        [TestCase("Password", 60)]
        [TestCase("qwe", 20)]
        [TestCase("Password123?", 80)]
        [TestCase("Password123 ", 80)]
        public void ScoreMatchesPassedRules(string password, int expected)
        {
            var service = new PasswordValidatorService(new IPasswordRule[]
            {
                new MinLengthRule(), new DigitRule(), new SpecialCharRule(),
                new LowercaseRule(), new UppercaseRule()
            }, _logMock.Object);
            var result = service.Validate(password);
            result.Score.Should().Be(expected);
            result.IsValid.Should().Be(expected == 100);
        }

        [Test]
        public void NullPasswordShouldReturnFailure()
        {
            string? password = null;

            var rules = new List<IPasswordRule>();
            var logMock = new Mock<ILogService>();

            var service = new PasswordValidatorService(rules, logMock.Object);

            var result = service.Validate(password);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().NotBeNull();
        }
        [Test]
        public void EmptyPasswordShouldReturnFailure()
        {
            var rules = new List<IPasswordRule>();
            var logMock = new Mock<ILogService>();

            var service = new PasswordValidatorService(rules, logMock.Object);

            var result = service.Validate("");

            result.IsValid.Should().BeFalse();
        }
        [Test]
        public void TooShortPasswordShouldFail()
        {
            var ruleMock = new Mock<IPasswordRule>();
            var logMock = new Mock<ILogService>();

            ruleMock.Setup(r => r.Validate(It.IsAny<string>()))
                .Returns("Too short");

            var service = new PasswordValidatorService(
                new List<IPasswordRule> { ruleMock.Object },
                logMock.Object);

            var result = service.Validate("abc");

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain("Too short");
        }
        [Test]
        public void WhitespacePasswordShouldFail()
        {
            var ruleMock = new Mock<IPasswordRule>();
            var logMock = new Mock<ILogService>();

            ruleMock.Setup(r => r.Validate(It.IsAny<string>()))
                .Returns("Invalid password");

            var service = new PasswordValidatorService(
                new List<IPasswordRule> { ruleMock.Object },
                logMock.Object);

            var result = service.Validate("     ");

            result.IsValid.Should().BeFalse();
        }
        [Test]
        public void ValidPasswordShouldPass()
        {
            var rule1 = new Mock<IPasswordRule>();
            var rule2 = new Mock<IPasswordRule>();
            var logMock = new Mock<ILogService>();

            rule1.Setup(r => r.Validate(It.IsAny<string>()))
                .Returns((string?)null);

            rule2.Setup(r => r.Validate(It.IsAny<string>()))
                .Returns((string?)null);

            var service = new PasswordValidatorService(
                new List<IPasswordRule> { rule1.Object, rule2.Object },
                logMock.Object);

            var result = service.Validate("Password123!");

            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }
        [Test]
        public void ValidPasswordShouldReturnSuccess()
        {
            var password = "Password123!";

            _rule1Mock.Setup(r => r.Validate(password)).Returns((string?)null);
            _rule2Mock.Setup(r => r.Validate(password)).Returns((string?)null);

            var result = _service.Validate(password);

            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();

            _logMock.Verify(l => l.LogInfo(It.IsAny<string>()), Times.AtLeastOnce);
        }
        [Test]
        public void InvalidPasswordShouldReturnErrors()
        {
            var password = "abc";

            _rule1Mock.Setup(r => r.Validate(password))
                .Returns("Too short");

            _rule2Mock.Setup(r => r.Validate(password))
                .Returns("No digit");

            var result = _service.Validate(password);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(2);

            _logMock.Verify(l =>
                l.LogWarning(It.IsAny<string>()),
                Times.AtLeastOnce);
        }
       
    }
}

using Microsoft.Extensions.Logging;
using PasswordValidator.Application.Interfaces;

namespace PasswordValidator.Infrastructure.Logging
{
    public class LogService : ILogService
    {
        private readonly ILogger<LogService> _logger;

        public LogService(ILogger<LogService> logger)
        {
            _logger = logger;
        }

        public void LogInfo(string message)
        {
            _logger.LogInformation("{Message}", message);
        }

        public void LogWarning(string message)
        {
            _logger.LogWarning("{Message}", message);
        }

        public void LogError(Exception ex, string message)
        {
            _logger.LogError(ex, "{Message}", message);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PasswordValidator.Application.DTOs;
using PasswordValidator.Application.Interfaces;
using PasswordValidator.Domain.Entities;

namespace PasswordValidator.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly IPasswordValidatorService _service;
        public PasswordController(IPasswordValidatorService service)
        {
            _service = service;
        }

        [HttpPost("validate")]
        public IActionResult Validate([FromBody] PasswordRequest request)
        {
            var result = _service.Validate(request.Password);

            return Ok(ApiResponse<PasswordRuleResult>.Ok(result));
        }
    }
}

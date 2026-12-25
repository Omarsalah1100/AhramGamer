using GameManager.BLL;
using Microsoft.AspNetCore.Mvc;

namespace GameManager.Controllers
{
    // بدون [Authorize] عمداً - هذا الكنترولر يشتغل أول ما تنصب النظام، قبل ماكو أي مستخدم بعد
    [ApiController]
    [Route("api/[controller]")]
    public class SetupController : ControllerBase
    {
        private readonly clsUser _user;
        private readonly IConfiguration _config;

        public SetupController(clsUser user, IConfiguration config)
        {
            _user = user;
            _config = config;
        }

        private string ExpectedCode => _config["Activation:Code"] ?? "";

        [HttpGet("status")]
        public IActionResult Status()
        {
            var needsSetup = _user.GetAll().Count == 0;
            return Ok(new { needsSetup });
        }

        public class VerifyDto { public string Code { get; set; } = ""; }

        [HttpPost("verify-code")]
        public IActionResult VerifyCode([FromBody] VerifyDto dto)
        {
            if (_user.GetAll().Count > 0)
                return BadRequest("النظام مفعّل مسبقاً");

            if (string.IsNullOrEmpty(ExpectedCode) || dto.Code != ExpectedCode)
                return BadRequest("رمز التفعيل غير صحيح");

            return Ok();
        }

        public class CompleteDto
        {
            public string Code { get; set; } = "";
            public string UserName { get; set; } = "";
            public string Password { get; set; } = "";
        }

        [HttpPost("complete")]
        public IActionResult Complete([FromBody] CompleteDto dto)
        {
            if (_user.GetAll().Count > 0)
                return BadRequest("النظام مفعّل مسبقاً");

            if (string.IsNullOrEmpty(ExpectedCode) || dto.Code != ExpectedCode)
                return BadRequest("رمز التفعيل غير صحيح");

            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("اسم المستخدم وكلمة السر مطلوبين");

            _user.AddUser(dto.UserName.Trim(), dto.Password, "Admin");
            return Ok();
        }
    }
}
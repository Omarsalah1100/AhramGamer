using GameManager.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GameManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly clsUser _user;
        private readonly clsActivityLog _log;

        public AuthController(clsUser user, clsActivityLog log)
        {
            _user = user;
            _log = log;
        }

        public class LoginDto
        {
            public string UserName { get; set; } = "";
            public string Password { get; set; } = "";
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = _user.Login(dto.UserName, dto.Password);
            if (!result.Success)
            {
                return Unauthorized("اسم المستخدم أو كلمة السر غير صحيحة");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, dto.UserName),
                new Claim(ClaimTypes.Role, result.Role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            _log.Log(dto.UserName, "تسجيل دخول", null);

            return Ok(new { userName = dto.UserName, role = result.Role });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userName = User.Identity?.Name ?? "غير معروف";
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _log.Log(userName, "تسجيل خروج", null);
            return Ok();
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var userName = User.Identity?.Name ?? "";
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            return Ok(new { userName, role });
        }
    }
}
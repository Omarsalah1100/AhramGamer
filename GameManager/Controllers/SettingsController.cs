using GameManager.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameManager.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly clsSettings _settings;
        private readonly clsUser _user;
        private readonly clsActivityLog _log;
        private readonly IWebHostEnvironment _env;

        public SettingsController(clsSettings settings, clsUser user, clsActivityLog log, IWebHostEnvironment env)
        {
            _settings = settings;
            _user = user;
            _log = log;
            _env = env;
        }

        private string CurrentUser => User.Identity?.Name ?? "غير معروف";

        [HttpGet]
        public IActionResult Get()
        {
            var s = _settings.Get();
            return Ok(new { storeName = s.StoreName, address = s.Address, phone = s.Phone });
        }

        public class StoreDto
        {
            public string StoreName { get; set; } = "";
            public string? Address { get; set; }
            public string? Phone { get; set; }
        }

        [HttpPut]
        public IActionResult Update([FromBody] StoreDto dto)
        {
            _settings.Update(dto.StoreName, dto.Address, dto.Phone);
            _log.Log(CurrentUser, "تعديل بيانات المركز", dto.StoreName);
            return Ok();
        }

        [HttpPost("logo")]
        public async Task<IActionResult> UploadLogo(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("لا توجد صورة");

            var imagesFolder = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            // شعار المركز (يظهر بفاتورة الطباعة فقط) - منفصل عن شعار AhramGame الثابت بالقائمة الجانبية
            var path = Path.Combine(imagesFolder, "store-logo.jpg");
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _log.Log(CurrentUser, "تغيير شعار المركز", null);
            return Ok();
        }

        public class PasswordDto
        {
            public string NewPassword { get; set; } = "";
        }

        [HttpPut("password")]
        public IActionResult ChangePassword([FromBody] PasswordDto dto)
        {
            if (string.IsNullOrEmpty(dto.NewPassword))
                return BadRequest("كلمة السر مطلوبة");

            _user.ChangePassword(CurrentUser, dto.NewPassword);
            _log.Log(CurrentUser, "تغيير كلمة السر", null);
            return Ok();
        }
    }
}
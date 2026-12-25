using GameManager.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameManager.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly clsUser _user;
        private readonly clsActivityLog _log;

        public UsersController(clsUser user, clsActivityLog log)
        {
            _user = user;
            _log = log;
        }

        private string CurrentUser => User.Identity?.Name ?? "غير معروف";

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _user.GetAll().Select(u => new
            {
                id = u.Id,
                userName = u.UserName,
                role = u.Role,
                isActive = u.IsActive
            });
            return Ok(list);
        }

        public class AddUserDto
        {
            public string UserName { get; set; } = "";
            public string Password { get; set; } = "";
            public string Role { get; set; } = "Admin";
        }

        [HttpPost]
        public IActionResult Add([FromBody] AddUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrEmpty(dto.Password))
                return BadRequest("اسم المستخدم وكلمة السر مطلوبين");

            var id = _user.AddUser(dto.UserName, dto.Password, dto.Role);
            _log.Log(CurrentUser, "إضافة مستخدم", $"{dto.UserName} ({dto.Role})");
            return Ok(new { id });
        }

        public class UpdateUserDto
        {
            public string UserName { get; set; } = "";
            public string? Password { get; set; }
            public string Role { get; set; } = "Admin";
            public bool IsActive { get; set; } = true;
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateUserDto dto)
        {
            string? password = string.IsNullOrEmpty(dto.Password) ? null : dto.Password;
            _user.UpdateUser(id, dto.UserName, password, dto.Role, dto.IsActive);
            _log.Log(CurrentUser, "تعديل مستخدم", $"#{id} -> {dto.UserName} ({dto.Role})");
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _user.DeleteUser(id);
            _log.Log(CurrentUser, "إيقاف مستخدم", $"#{id}");
            return Ok();
        }
    }
}
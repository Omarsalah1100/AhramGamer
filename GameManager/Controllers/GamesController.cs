using GameManager.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameManager.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly clsGame _game;
        private readonly clsActivityLog _log;

        public GamesController(clsGame game, clsActivityLog log)
        {
            _game = game;
            _log = log;
        }

        private string CurrentUser => User.Identity?.Name ?? "غير معروف";

        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            var list = _game.GetCategories().Select(c => new { id = c.Id, name = c.Name });
            return Ok(list);
        }

        [HttpGet("byCategory/{categoryId}")]
        public IActionResult GetGamesByCategory(int categoryId)
        {
            var list = _game.GetGamesByCategory(categoryId).Select(g => new { id = g.Id, name = g.Name, price = g.Price });
            return Ok(list);
        }

        public class CategoryDto { public string Name { get; set; } = ""; }

        [HttpPost("categories")]
        public IActionResult AddCategory([FromBody] CategoryDto dto)
        {
            var id = _game.AddCategory(dto.Name);
            _log.Log(CurrentUser, "إضافة فئة", dto.Name);
            return Ok(new { id });
        }

        [HttpPut("categories/{id}")]
        public IActionResult UpdateCategory(int id, [FromBody] CategoryDto dto)
        {
            _game.UpdateCategory(id, dto.Name);
            _log.Log(CurrentUser, "تعديل فئة", $"#{id} -> {dto.Name}");
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("categories/{id}")]
        public IActionResult DeleteCategory(int id)
        {
            _game.DeleteCategory(id);
            _log.Log(CurrentUser, "حذف فئة", $"#{id}");
            return Ok();
        }

        public class GameDto { public int CategoryId { get; set; } public string Name { get; set; } = ""; public decimal Price { get; set; } }

        [HttpPost("games")]
        public IActionResult AddGame([FromBody] GameDto dto)
        {
            var id = _game.AddGame(dto.CategoryId, dto.Name, dto.Price);
            _log.Log(CurrentUser, "إضافة لعبة", $"{dto.Name} ({dto.Price})");
            return Ok(new { id });
        }

        [HttpPut("games/{id}")]
        public IActionResult UpdateGame(int id, [FromBody] GameDto dto)
        {
            _game.UpdateGame(id, dto.CategoryId, dto.Name, dto.Price);
            _log.Log(CurrentUser, "تعديل لعبة", $"#{id} -> {dto.Name} ({dto.Price})");
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("games/{id}")]
        public IActionResult DeleteGame(int id)
        {
            _game.DeleteGame(id);
            _log.Log(CurrentUser, "حذف لعبة", $"#{id}");
            return Ok();
        }
    }
}
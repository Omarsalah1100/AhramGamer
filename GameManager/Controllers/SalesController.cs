using GameManager.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameManager.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly clsSale _sale;
        private readonly clsActivityLog _log;

        public SalesController(clsSale sale, clsActivityLog log)
        {
            _sale = sale;
            _log = log;
        }

        private string CurrentUser => User.Identity?.Name ?? "غير معروف";

        public class SaleItemDto
        {
            public int GameId { get; set; }
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public int Qty { get; set; }
        }

        public class SaleDto
        {
            public List<SaleItemDto> Items { get; set; } = new();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _sale.GetAll().Select(s => new
            {
                id = s.Id,
                date = s.SaleDate,
                userName = s.UserName,
                total = s.Total
            });
            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var sale = _sale.GetById(id);
            if (sale == null) return NotFound();

            return Ok(new
            {
                id = sale.Value.Id,
                date = sale.Value.SaleDate,
                userName = sale.Value.UserName,
                total = sale.Value.Total,
                items = sale.Value.Items.Select(i => new { gameId = i.GameId, name = i.Name, price = i.Price, qty = i.Qty })
            });
        }

        [HttpPost]
        public IActionResult Create([FromBody] SaleDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("لا توجد عناصر بالفاتورة");

            var items = dto.Items.Select(i => (i.GameId, i.Name, i.Price, i.Qty)).ToList();
            var id = _sale.SaveSale(CurrentUser, items);
            var total = items.Sum(i => i.Price * i.Qty);
            _log.Log(CurrentUser, "بيع فاتورة", $"فاتورة #{id} - المجموع {total}");
            return Ok(new { id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] SaleDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("لا توجد عناصر بالفاتورة");

            var items = dto.Items.Select(i => (i.GameId, i.Name, i.Price, i.Qty)).ToList();
            _sale.UpdateSale(id, items);
            var total = items.Sum(i => i.Price * i.Qty);
            _log.Log(CurrentUser, "تعديل فاتورة", $"فاتورة #{id} - المجموع الجديد {total}");
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _sale.DeleteSale(id);
            _log.Log(CurrentUser, "حذف فاتورة", $"فاتورة #{id}");
            return Ok();
        }
    }
}
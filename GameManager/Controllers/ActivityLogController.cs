using GameManager.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameManager.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ActivityLogController : ControllerBase
    {
        private readonly clsActivityLog _log;

        public ActivityLogController(clsActivityLog log)
        {
            _log = log;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _log.GetAll().Select(l => new
            {
                id = l.Id,
                date = l.LogDate,
                userName = l.UserName,
                action = l.Action,
                details = l.Details
            });
            return Ok(list);
        }
    }
}
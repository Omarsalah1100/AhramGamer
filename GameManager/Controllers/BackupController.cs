using GameManager.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameManager.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class BackupController : ControllerBase
    {
        private readonly clsBackup _backup;
        private readonly clsSettings _settings;
        private readonly clsActivityLog _log;
        private readonly IWebHostEnvironment _env;

        public BackupController(clsBackup backup, clsSettings settings, clsActivityLog log, IWebHostEnvironment env)
        {
            _backup = backup;
            _settings = settings;
            _log = log;
            _env = env;
        }

        private string CurrentUser => User.Identity?.Name ?? "غير معروف";

        private string GetFolder()
        {
            var s = _settings.Get();
            if (!string.IsNullOrWhiteSpace(s.BackupFolder))
                return s.BackupFolder!;

            // مجلد افتراضي إذا ما حدد المستخدم مسار بعد
            return Path.Combine(_env.ContentRootPath, "Backups");
        }

        public class FolderDto { public string Folder { get; set; } = ""; }

        [HttpGet("folder")]
        public IActionResult GetFolderPath()
        {
            return Ok(new { folder = GetFolder() });
        }

        [HttpPut("folder")]
        public IActionResult SetFolder([FromBody] FolderDto dto)
        {
            // المسار اختياري - إذا جا فاضي نخزنه فاضي وترجع GetFolder() تستخدم المجلد الافتراضي
            _settings.UpdateBackupFolder(dto.Folder ?? "");
            _log.Log(CurrentUser, "تغيير مسار النسخ الاحتياطي", string.IsNullOrWhiteSpace(dto.Folder) ? "مسار افتراضي" : dto.Folder);
            return Ok();
        }

        [HttpGet("list")]
        public IActionResult List()
        {
            var folder = GetFolder();
            var files = _backup.ListBackups(folder)
                .Select(f => new { fileName = f.FileName, date = f.Modified, sizeMb = Math.Round(f.SizeBytes / 1024.0 / 1024.0, 2) });
            return Ok(new { folder, files });
        }

        [HttpPost]
        public IActionResult CreateBackup()
        {
            try
            {
                var folder = GetFolder();
                var fileName = _backup.Backup(folder);
                _log.Log(CurrentUser, "نسخة احتياطية لقاعدة البيانات", fileName);
                return Ok(new { fileName });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "فشل أخذ النسخة الاحتياطية: " + ex.Message);
            }
        }

        // تنزيل ملف .bak لحاسبتك - حتى تگدر تنگله لفلاشة أو حاسبة ثانية
        [HttpGet("download/{fileName}")]
        public IActionResult Download(string fileName)
        {
            var folder = GetFolder();
            var fullPath = Path.Combine(folder, fileName);
            if (!System.IO.File.Exists(fullPath))
                return NotFound("الملف غير موجود");

            var bytes = System.IO.File.ReadAllBytes(fullPath);
            return File(bytes, "application/octet-stream", fileName);
        }

        // رفع ملف .bak من حاسبة ثانية (أو فلاشة) حتى تحطه بمجلد النسخ وتگدر تسويله Restore
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("لم يتم اختيار ملف");

            if (!file.FileName.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
                return BadRequest("يجب أن يكون الملف بصيغة bak.");

            var folder = GetFolder();
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fullPath = Path.Combine(folder, file.FileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _log.Log(CurrentUser, "رفع ملف نسخة احتياطية", file.FileName);
            return Ok(new { fileName = file.FileName });
        }

        public class RestoreDto { public string FileName { get; set; } = ""; }

        [HttpPost("restore")]
        public IActionResult Restore([FromBody] RestoreDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FileName))
                return BadRequest("اسم الملف مطلوب");

            try
            {
                var folder = GetFolder();
                _backup.Restore(folder, dto.FileName);
                _log.Log(CurrentUser, "استعادة قاعدة البيانات", dto.FileName);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "فشلت الاستعادة: " + ex.Message);
            }
        }
    }
}
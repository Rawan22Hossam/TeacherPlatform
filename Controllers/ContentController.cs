using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Data;
using TeacherPlatform.Models;

namespace TeacherPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContentController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _db;

        public ContentController(IWebHostEnvironment env, ApplicationDbContext db)
        {
            _env = env;
            _db = db;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string title, [FromForm] string description)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var uploadPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, file.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var content = new Content
            {
                Title = title,
                Description = description,
                FilePath = $"/uploads/{file.FileName}",
            };

            _db.Contents.Add(content);
            await _db.SaveChangesAsync();

            return Ok(content);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contents = await _db.Contents.ToListAsync(); 
            return Ok(contents);
        }
    }
}

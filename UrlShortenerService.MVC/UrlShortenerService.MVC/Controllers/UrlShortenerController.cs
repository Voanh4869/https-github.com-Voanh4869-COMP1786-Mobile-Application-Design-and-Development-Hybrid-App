using Microsoft.AspNetCore.Mvc;
using UrlShortenerService.MVC.Data;
using UrlShortenerService.MVC.Data.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace UrlShortenerService.MVC.Controllers
{
    // Ensure explicit controller route so "/UrlShortener" maps reliably in Razor Pages projects
    [Route("UrlShortener")]
    public class UrlShortenerController : Controller
    {
        private readonly AppDbContext _db;

        public UrlShortenerController(AppDbContext db) => _db = db;

        // GET /UrlShortener
        [HttpGet("")]
        public IActionResult Index() => View();  

        // POST /UrlShortener/Shorten
        [HttpPost("Shorten")]
        public async Task<IActionResult> Shorten(string originalUrl)
        {
            if (string.IsNullOrWhiteSpace(originalUrl) ||
                !Uri.IsWellFormedUriString(originalUrl, UriKind.Absolute))
            {
                ViewBag.Error = "Please enter a valid absolute URL.";
                return View("Index");
            }

            string shortCode = GenerateShortCode();

            while (_db.ShortUrls.Any(s => s.ShortCode == shortCode))
            {
                shortCode = GenerateShortCode();
            }

            var entity = new ShortUrl
            {
                OriginalUrl = originalUrl,
                ShortCode = shortCode,
                CreatedAt = DateTime.UtcNow
            };

            _db.ShortUrls.Add(entity);
            await _db.SaveChangesAsync();

            var host = $"{Request.Scheme}://{Request.Host}";
            ViewBag.ShortUrl = $"{Request.Scheme}://{Request.Host}/{shortCode}";
            return View("Result");
        }

        // GET /{shortCode} handled via Program.cs route (see next file)
        [HttpGet("/{shortCode}")]

        public IActionResult RedirectToOriginal(string shortCode)
        {
            if (string.IsNullOrWhiteSpace(shortCode))
                return NotFound();

            var entry = _db.ShortUrls.FirstOrDefault(s => s.ShortCode == shortCode);
            if (entry == null)
                return NotFound();

            return Redirect(entry.OriginalUrl);
        }

        private static string GenerateShortCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8);
        }
    }
}
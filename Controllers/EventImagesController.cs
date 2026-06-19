using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Data;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class EventImagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventImagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EventImages/Create?eventId=1
        public IActionResult Create(int eventId)
        {
            ViewData["EventId"] = eventId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventImage_BCS240034 image)
        {
            if (!_context.Events.Any(e => e.Id == image.EventId))
                return NotFound("Event not found");

            if (ModelState.IsValid)
            {
                if (image.IsThumbnail)
                {
                    // unset other thumbnails
                    var others = _context.EventImages.Where(i => i.EventId == image.EventId && i.IsThumbnail);
                    foreach (var o in others)
                        o.IsThumbnail = false;
                }
                _context.Add(image);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Events", new { id = image.EventId });
            }
            ViewData["EventId"] = image.EventId;
            return View(image);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var img = await _context.EventImages.Include(i => i.Event).FirstOrDefaultAsync(i => i.Id == id);
            if (img == null) return NotFound();
            return View(img);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var img = await _context.EventImages.FindAsync(id);
            if (img == null) return NotFound();
            _context.EventImages.Remove(img);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Events", new { id = img.EventId });
        }
    }
}

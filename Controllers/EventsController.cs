using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Data;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Events
        public async Task<IActionResult> Index(string? search, int? categoryId, DateTime? startFrom, DateTime? startTo, string? sort)
        {
            var query = _context.Events
                .Include(e => e.EventCategory)
                .Include(e => e.EventImages)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Name.Contains(search) || e.Location.Contains(search));
            }

            if (categoryId.HasValue)
                query = query.Where(e => e.EventCategoryId == categoryId.Value);

            if (startFrom.HasValue)
                query = query.Where(e => e.StartDate >= startFrom.Value);

            if (startTo.HasValue)
                query = query.Where(e => e.StartDate <= startTo.Value);

            query = sort switch
            {
                "start" => query.OrderBy(e => e.StartDate),
                "priceAsc" => query.OrderBy(e => e.Price),
                "priceDesc" => query.OrderByDescending(e => e.Price),
                _ => query.OrderBy(e => e.StartDate)
            };

            var categories = await _context.EventCategories.ToListAsync();

            var list = await query.ToListAsync();

            ViewData["Categories"] = categories;
            ViewData["Search"] = search;
            ViewData["CategoryId"] = categoryId;
            ViewData["StartFrom"] = startFrom?.ToString("yyyy-MM-dd") ?? string.Empty;
            ViewData["StartTo"] = startTo?.ToString("yyyy-MM-dd") ?? string.Empty;
            ViewData["Sort"] = sort;

            return View(list);
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.EventCategory)
                .Include(e => e.EventImages)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (@event == null) return NotFound();

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            ViewData["Categories"] = _context.EventCategories.ToList();
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event_BCS240034 @event)
        {
            if (@event.EndDate <= @event.StartDate)
                ModelState.AddModelError("EndDate", "EndDate must be greater than StartDate");

            if (!_context.EventCategories.Any(c => c.Id == @event.EventCategoryId))
                ModelState.AddModelError("EventCategoryId", "Selected category does not exist");

            if (_context.Events.Any(e => e.Name == @event.Name && e.StartDate == @event.StartDate))
                ModelState.AddModelError("Name", "An event with the same name and start time already exists");

            if (ModelState.IsValid)
            {
                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Categories"] = _context.EventCategories.ToList();
            return View(@event);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events.FindAsync(id);
            if (@event == null) return NotFound();
            ViewData["Categories"] = _context.EventCategories.ToList();
            return View(@event);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event_BCS240034 @event)
        {
            if (id != @event.Id) return NotFound();

            if (@event.EndDate <= @event.StartDate)
                ModelState.AddModelError("EndDate", "EndDate must be greater than StartDate");

            if (!_context.EventCategories.Any(c => c.Id == @event.EventCategoryId))
                ModelState.AddModelError("EventCategoryId", "Selected category does not exist");

            if (_context.Events.Any(e => e.Id != @event.Id && e.Name == @event.Name && e.StartDate == @event.StartDate))
                ModelState.AddModelError("Name", "An event with the same name and start time already exists");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Events.Any(e => e.Id == @event.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Categories"] = _context.EventCategories.ToList();
            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.EventImages)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (@event == null) return NotFound();

            var now = DateTime.UtcNow;
            if (@event.StartDate <= now && now <= @event.EndDate)
            {
                TempData["Error"] = "Cannot delete an event that is currently running.";
                return RedirectToAction(nameof(Index));
            }

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event == null) return NotFound();

            var now = DateTime.UtcNow;
            if (@event.StartDate <= now && now <= @event.EndDate)
            {
                TempData["Error"] = "Cannot delete an event that is currently running.";
                return RedirectToAction(nameof(Index));
            }

            _context.Events.Remove(@event);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

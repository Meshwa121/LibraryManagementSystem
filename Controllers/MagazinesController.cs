using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Filters;

namespace LibraryManagement.Controllers
{
    [RequireLogin]
    public class MagazinesController : Controller
    {
        private readonly LibraryContext _context;

        public MagazinesController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Magazines
        public async Task<IActionResult> Index()
        {
            var magazines = await _context.Magazines.AsNoTracking().ToListAsync();
            return View(magazines);
        }

        // GET: Magazines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return View("NotFound");

            var magazine = await _context.Magazines.AsNoTracking().FirstOrDefaultAsync(m => m.MagazineId == id);
            if (magazine == null) return View("NotFound");

            return View(magazine);
        }

        // GET: Magazines/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Magazines/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Magazine magazine)
        {
            if (ModelState.IsValid)
            {
                _context.Magazines.Add(magazine);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully added magazine: {magazine.MagazineName}.";
                return RedirectToAction(nameof(Index));
            }
            return View(magazine);
        }

        // GET: Magazines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return View("NotFound");

            var magazine = await _context.Magazines.AsNoTracking().FirstOrDefaultAsync(m => m.MagazineId == id);
            if (magazine == null) return View("NotFound");

            return View(magazine);
        }

        // POST: Magazines/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Magazine magazine)
        {
            if (ModelState.IsValid)
            {
                var existingMagazine = await _context.Magazines.FindAsync(id);
                if (existingMagazine == null) return View("NotFound");

                existingMagazine.MagazineName = magazine.MagazineName;
                existingMagazine.Publisher = magazine.Publisher;
                existingMagazine.ISSN = magazine.ISSN;
                existingMagazine.PublishedDate = magazine.PublishedDate;
                existingMagazine.IsAvailable = magazine.IsAvailable;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully updated magazine: {magazine.MagazineName}.";
                return RedirectToAction(nameof(Index));
            }
            return View(magazine);
        }

        // GET: Magazines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return View("NotFound");

            var magazine = await _context.Magazines.AsNoTracking().FirstOrDefaultAsync(m => m.MagazineId == id);
            if (magazine == null) return View("NotFound");

            return View(magazine);
        }

        // POST: Magazines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var magazine = await _context.Magazines.FindAsync(id);
            if (magazine != null)
            {
                _context.Magazines.Remove(magazine);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully deleted magazine: {magazine.MagazineName}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Filters;

namespace LibraryManagement.Controllers
{
    [RequireLogin]
    public class NewspapersController : Controller
    {
        private readonly LibraryContext _context;

        public NewspapersController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Newspapers
        public async Task<IActionResult> Index()
        {
            var newspapers = await _context.Newspapers.AsNoTracking().ToListAsync();
            return View(newspapers);
        }

        // GET: Newspapers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return View("NotFound");

            var newspaper = await _context.Newspapers.AsNoTracking().FirstOrDefaultAsync(n => n.NewspaperId == id);
            if (newspaper == null) return View("NotFound");

            return View(newspaper);
        }

        // GET: Newspapers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Newspapers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Newspaper newspaper)
        {
            if (ModelState.IsValid)
            {
                _context.Newspapers.Add(newspaper);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully added newspaper: {newspaper.NewspaperName}.";
                return RedirectToAction(nameof(Index));
            }
            return View(newspaper);
        }

        // GET: Newspapers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return View("NotFound");

            var newspaper = await _context.Newspapers.AsNoTracking().FirstOrDefaultAsync(n => n.NewspaperId == id);
            if (newspaper == null) return View("NotFound");

            return View(newspaper);
        }

        // POST: Newspapers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Newspaper newspaper)
        {
            if (ModelState.IsValid)
            {
                var existingNewspaper = await _context.Newspapers.FindAsync(id);
                if (existingNewspaper == null) return View("NotFound");

                existingNewspaper.NewspaperName = newspaper.NewspaperName;
                existingNewspaper.Publisher = newspaper.Publisher;
                existingNewspaper.ISSN = newspaper.ISSN;
                existingNewspaper.PublishedDate = newspaper.PublishedDate;
                existingNewspaper.IsAvailable = newspaper.IsAvailable;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully updated newspaper: {newspaper.NewspaperName}.";
                return RedirectToAction(nameof(Index));
            }
            return View(newspaper);
        }

        // GET: Newspapers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return View("NotFound");

            var newspaper = await _context.Newspapers.AsNoTracking().FirstOrDefaultAsync(n => n.NewspaperId == id);
            if (newspaper == null) return View("NotFound");

            return View(newspaper);
        }

        // POST: Newspapers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var newspaper = await _context.Newspapers.FindAsync(id);
            if (newspaper != null)
            {
                _context.Newspapers.Remove(newspaper);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully deleted newspaper: {newspaper.NewspaperName}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
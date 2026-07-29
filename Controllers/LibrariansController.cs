using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Filters;

namespace LibraryManagement.Controllers
{
    [RequireLogin]
    public class LibrariansController : Controller
    {
        private readonly LibraryContext _context;

        public LibrariansController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Librarians
        public async Task<IActionResult> Index()
        {
            var librarians = await _context.Librarians.AsNoTracking().ToListAsync();
            return View(librarians);
        }

        // GET: Librarians/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return View("NotFound");

            var librarian = await _context.Librarians.AsNoTracking().FirstOrDefaultAsync(l => l.LibrarianId == id);
            if (librarian == null) return View("NotFound");

            return View(librarian);
        }

        // GET: Librarians/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Librarians/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Librarian librarian)
        {
            if (ModelState.IsValid)
            {
                _context.Librarians.Add(librarian);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully added librarian: {librarian.Name}.";
                return RedirectToAction(nameof(Index));
            }
            return View(librarian);
        }

        // GET: Librarians/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return View("NotFound");

            var librarian = await _context.Librarians.AsNoTracking().FirstOrDefaultAsync(l => l.LibrarianId == id);
            if (librarian == null) return View("NotFound");

            return View(librarian);
        }

        // POST: Librarians/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Librarian librarian)
        {
            if (ModelState.IsValid)
            {
                var existingLibrarian = await _context.Librarians.FindAsync(id);
                if (existingLibrarian == null) return View("NotFound");

                existingLibrarian.Name = librarian.Name;
                existingLibrarian.Age = librarian.Age;
                existingLibrarian.Phone = librarian.Phone;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully updated librarian: {librarian.Name}.";
                return RedirectToAction(nameof(Index));
            }
            return View(librarian);
        }

        // GET: Librarians/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return View("NotFound");

            var librarian = await _context.Librarians.AsNoTracking().FirstOrDefaultAsync(l => l.LibrarianId == id);
            if (librarian == null) return View("NotFound");

            return View(librarian);
        }

        // POST: Librarians/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var librarian = await _context.Librarians.FindAsync(id);
            if (librarian != null)
            {
                _context.Librarians.Remove(librarian);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully deleted librarian: {librarian.Name}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
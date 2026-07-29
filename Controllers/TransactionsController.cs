using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Filters;

namespace LibraryManagement.Controllers
{
    [RequireLogin]
    public class TransactionsController : Controller
    {
        private readonly LibraryContext _context;

        public TransactionsController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Transactions
        public async Task<IActionResult> Index()
        {
            var records = await _context.BorrowRecords
                .Include(r => r.Book)
                .AsNoTracking()
                .OrderByDescending(r => r.BorrowDate)
                .ToListAsync();
            return View(records);
        }

        // GET: Transactions/Borrow
        public async Task<IActionResult> Borrow()
        {
            var availableBooks = await _context.Books
                .AsNoTracking()
                .Where(b => b.IsAvailable)
                .ToListAsync();

            ViewBag.Books = availableBooks;
            return View();
        }

        // POST: Transactions/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(BorrowRecord record)
        {
            var book = await _context.Books.FindAsync(record.BookId);
            if (book == null || !book.IsAvailable)
            {
                ModelState.AddModelError("", "Selected book is not available for borrowing.");
            }

            if (ModelState.IsValid)
            {
                record.BorrowDate = DateTime.UtcNow;
                record.ReturnDate = null;

                _context.BorrowRecords.Add(record);
                book!.IsAvailable = false;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully recorded borrow for: {book.Title}.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Books = await _context.Books.AsNoTracking().Where(b => b.IsAvailable).ToListAsync();
            return View(record);
        }

        // GET: Transactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return View("NotFound");

            var record = await _context.BorrowRecords
                .Include(r => r.Book)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.BorrowRecordId == id);

            if (record == null) return View("NotFound");

            return View(record);
        }

        // POST: Transactions/Return/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords.FindAsync(id);
            if (record == null) return View("NotFound");

            record.ReturnDate = DateTime.UtcNow;

            var book = await _context.Books.FindAsync(record.BookId);
            if (book != null)
            {
                book.IsAvailable = true;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Book successfully marked as returned.";
            return RedirectToAction(nameof(Index));
        }
    }
}
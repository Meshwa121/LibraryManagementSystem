using LibraryManagement.Models;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Filters;

namespace LibraryManagement.Controllers
{
    [RequireLogin]
    public class DashboardController : Controller
    {
        private readonly LibraryContext _context;

        public DashboardController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                TotalBooks = await _context.Books.CountAsync(),
                TotalMagazines = await _context.Magazines.CountAsync(),
                TotalNewspapers = await _context.Newspapers.CountAsync(),
                TotalMembers = await _context.Students.CountAsync(),
                TotalLibrarians = await _context.Librarians.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                ActiveBorrows = await _context.BorrowRecords.CountAsync(r => r.ReturnDate == null),
                RecentActivity = await _context.BorrowRecords
                    .Include(r => r.Book)
                    .AsNoTracking()
                    .OrderByDescending(r => r.BorrowDate)
                    .Take(5)
                    .Select(r => new RecentActivityItem
                    {
                        BookTitle = r.Book != null ? r.Book.Title : "Unknown",
                        BorrowerName = r.BorrowerName,
                        BorrowDate = r.BorrowDate,
                        ReturnDate = r.ReturnDate
                    })
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
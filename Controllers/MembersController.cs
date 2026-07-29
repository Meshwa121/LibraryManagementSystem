using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Filters;

namespace LibraryManagement.Controllers
{
    [RequireLogin]
    public class MembersController : Controller
    {
        private readonly LibraryContext _context;

        public MembersController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Members
        public async Task<IActionResult> Index()
        {
            var members = await _context.Students.AsNoTracking().ToListAsync();
            return View(members);
        }

        // GET: Members/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return View("NotFound");

            var member = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentId == id);
            if (member == null) return View("NotFound");

            return View(member);
        }

        // GET: Members/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Members/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student member)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(member);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully added member: {member.StudentName}.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // GET: Members/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return View("NotFound");

            var member = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentId == id);
            if (member == null) return View("NotFound");

            return View(member);
        }

        // POST: Members/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student member)
        {
            if (ModelState.IsValid)
            {
                var existingMember = await _context.Students.FindAsync(id);
                if (existingMember == null) return View("NotFound");

                existingMember.StudentName = member.StudentName;
                existingMember.Email = member.Email;
                existingMember.Phone = member.Phone;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully updated member: {member.StudentName}.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // GET: Members/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return View("NotFound");

            var member = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentId == id);
            if (member == null) return View("NotFound");

            return View(member);
        }

        // POST: Members/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var member = await _context.Students.FindAsync(id);
            if (member != null)
            {
                _context.Students.Remove(member);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully deleted member: {member.StudentName}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
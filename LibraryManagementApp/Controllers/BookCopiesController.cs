// Controller: BookCopiesController
// Purpose: Handle CRUD operations for BookCopy entities and return views for listing, creating, editing, and deleting book copies.

using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApp.Data;
using LibraryManagementApp.Models;

namespace LibraryManagementApp.Controllers
{
    public class BookCopiesController : Controller
    {
        private readonly LibraryContext _context;

        public BookCopiesController(LibraryContext context)
        {
            _context = context;
        }

        // GET: BookCopies
        public async Task<IActionResult> Index()
        {
            var libraryContext = _context.BookCopies.Include(b => b.Book).Include(b => b.Branch);
            return View(await libraryContext.ToListAsync());
        }

        // GET: BookCopies/Details?bookId=1&branchId=2
        public async Task<IActionResult> Details(int bookId, int branchId)
        {
            var bookCopy = await _context.BookCopies
                .Include(b => b.Book)
                .Include(b => b.Branch)
                .FirstOrDefaultAsync(m => m.BookID == bookId && m.BranchID == branchId);

            if (bookCopy == null) return NotFound();
            return View(bookCopy);
        }

        // GET: BookCopies/Create
        public IActionResult Create()
        {
            ViewBag.BookID = new SelectList(_context.Books.OrderBy(b => b.Title), "BookID", "Title");
            ViewBag.BranchID = new SelectList(_context.LibraryBranches.OrderBy(lb => lb.BranchName), "BranchID", "BranchName");
            return View();
        }

        // POST: BookCopies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookID,BranchID,Number_of_Copies")] BookCopy bookCopy)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bookCopy);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.BookID = new SelectList(_context.Books.OrderBy(b => b.Title), "BookID", "Title", bookCopy.BookID);
            ViewBag.BranchID = new SelectList(_context.LibraryBranches.OrderBy(lb => lb.BranchName), "BranchID", "BranchName", bookCopy.BranchID);
            return View(bookCopy);
        }

        // GET: BookCopies/Edit?bookId=1&branchId=2
        public async Task<IActionResult> Edit(int bookId, int branchId)
        {
            var bookCopy = await _context.BookCopies.FindAsync(bookId, branchId);
            if (bookCopy == null) return NotFound();

            ViewBag.BookID = new SelectList(_context.Books.OrderBy(b => b.Title), "BookID", "Title", bookCopy.BookID);
            ViewBag.BranchID = new SelectList(_context.LibraryBranches.OrderBy(lb => lb.BranchName), "BranchID", "BranchName", bookCopy.BranchID);
            return View(bookCopy);
        }

        // POST: BookCopies/Edit?bookId=1&branchId=2
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int bookId, int branchId, [Bind("BookID,BranchID,Number_of_Copies")] BookCopy bookCopy)
        {
            if (bookId != bookCopy.BookID || branchId != bookCopy.BranchID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bookCopy);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookCopyExists(bookCopy.BookID, bookCopy.BranchID)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.BookID = new SelectList(_context.Books.OrderBy(b => b.Title), "BookID", "Title", bookCopy.BookID);
            ViewBag.BranchID = new SelectList(_context.LibraryBranches.OrderBy(lb => lb.BranchName), "BranchID", "BranchName", bookCopy.BranchID);
            return View(bookCopy);
        }

        // GET: BookCopies/Delete?bookId=1&branchId=2
        public async Task<IActionResult> Delete(int bookId, int branchId)
        {
            var bookCopy = await _context.BookCopies
                .Include(b => b.Book)
                .Include(b => b.Branch)
                .FirstOrDefaultAsync(m => m.BookID == bookId && m.BranchID == branchId);

            if (bookCopy == null) return NotFound();
            return View(bookCopy);
        }

        // POST: BookCopies/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int bookId, int branchId)
        {
            var bookCopy = await _context.BookCopies.FindAsync(bookId, branchId);
            if (bookCopy != null) _context.BookCopies.Remove(bookCopy);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookCopyExists(int bookId, int branchId)
        {
            return _context.BookCopies.Any(e => e.BookID == bookId && e.BranchID == branchId);
        }
    }
}

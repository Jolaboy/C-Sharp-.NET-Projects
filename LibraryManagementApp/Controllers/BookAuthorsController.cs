// Controller: BookAuthorsController
// Purpose: Handle CRUD operations for BookAuthor relationships between Books and Authors

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApp.Data;
using LibraryManagementApp.Models;

namespace LibraryManagementApp.Controllers
{
    // Controller: BookAuthorsController
    // Purpose: Handle CRUD operations for BookAuthor relationships between Books and Authors
    public class BookAuthorsController : Controller
    {
        private readonly LibraryContext _context;

        public BookAuthorsController(LibraryContext context)
        {
            _context = context;
        }

        // GET: BookAuthors
        public async Task<IActionResult> Index()
        {
            var libraryContext = _context.BookAuthors.Include(b => b.Book);
            return View(await libraryContext.ToListAsync());
        }

        // GET: BookAuthors/Details?bookId=1&authorName=Name
        public async Task<IActionResult> Details(int? bookId, string? authorName)
        {
            if (bookId == null || authorName == null)
            {
                return NotFound();
            }

            var bookAuthor = await _context.BookAuthors
                .Include(b => b.Book)
                .FirstOrDefaultAsync(m => m.BookID == bookId && m.AuthorName == authorName);
            if (bookAuthor == null)
            {
                return NotFound();
            }

            return View(bookAuthor);
        }

        // GET: BookAuthors/Create
        public IActionResult Create()
        {
            ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID");
            return View();
        }

        // POST: BookAuthors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookID,AuthorName")] BookAuthor bookAuthor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bookAuthor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID", bookAuthor.BookID);
            return View(bookAuthor);
        }

        // GET: BookAuthors/Edit?bookId=1&authorName=Name
        public async Task<IActionResult> Edit(int? bookId, string? authorName)
        {
            if (bookId == null || authorName == null)
            {
                return NotFound();
            }

            var bookAuthor = await _context.BookAuthors.FindAsync(bookId, authorName);
            if (bookAuthor == null)
            {
                return NotFound();
            }
            ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID", bookAuthor.BookID);
            return View(bookAuthor);
        }

        // POST: BookAuthors/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int origBookId, string origAuthorName, [Bind("BookID,AuthorName")] BookAuthor bookAuthor)
        {
            if (!ModelState.IsValid)
            {
                ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID", bookAuthor.BookID);
                return View(bookAuthor);
            }

            // if keys unchanged, nothing to change (or ensure record exists)
            if (origBookId == bookAuthor.BookID && origAuthorName == bookAuthor.AuthorName)
            {
                // nothing changed, redirect
                return RedirectToAction(nameof(Index));
            }

            // if target exists, prevent duplicate
            if (_context.BookAuthors.Any(e => e.BookID == bookAuthor.BookID && e.AuthorName == bookAuthor.AuthorName))
            {
                ModelState.AddModelError(string.Empty, "A BookAuthor with the provided BookID and AuthorName already exists.");
                ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID", bookAuthor.BookID);
                return View(bookAuthor);
            }

            // perform key change: remove old entry and add new
            var existing = await _context.BookAuthors.FindAsync(origBookId, origAuthorName);
            if (existing != null)
            {
                _context.BookAuthors.Remove(existing);
            }
            _context.BookAuthors.Add(bookAuthor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: BookAuthors/Delete?bookId=1&authorName=Name
        public async Task<IActionResult> Delete(int? bookId, string? authorName)
        {
            if (bookId == null || authorName == null)
            {
                return NotFound();
            }

            var bookAuthor = await _context.BookAuthors
                .Include(b => b.Book)
                .FirstOrDefaultAsync(m => m.BookID == bookId && m.AuthorName == authorName);
            if (bookAuthor == null)
            {
                return NotFound();
            }

            return View(bookAuthor);
        }

        // POST: BookAuthors/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int BookID, string AuthorName)
        {
            var bookAuthor = await _context.BookAuthors.FindAsync(BookID, AuthorName);
            if (bookAuthor != null)
            {
                _context.BookAuthors.Remove(bookAuthor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookAuthorExists(int bookId, string authorName)
        {
            return _context.BookAuthors.Any(e => e.BookID == bookId && e.AuthorName == authorName);
        }
    }
}

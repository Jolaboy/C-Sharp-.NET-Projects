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
    // Controller: BookLoansController
    // Purpose: Handle CRUD operations for BookLoan entities. Provides standard MVC actions
    //          (Index, Details, Create, Edit, Delete) and supports modal-based editing via AJAX.
    public class BookLoansController : Controller
    {
        private readonly LibraryContext _context;

        public BookLoansController(LibraryContext context)
        {
            _context = context;
        }

        // GET: BookLoans
        public async Task<IActionResult> Index()
        {
            var libraryContext = _context.BookLoans.Include(b => b.Book).Include(b => b.Branch).Include(b => b.Borrower);
            return View(await libraryContext.ToListAsync());
        }

        // GET: BookLoans/Details?bookId=1&branchId=2&cardNo=3
        public async Task<IActionResult> Details(int? bookId, int? branchId, int? cardNo)
        {
            if (bookId == null || branchId == null || cardNo == null)
            {
                return NotFound();
            }

            var bookLoan = await _context.BookLoans
                .Include(b => b.Book)
                .Include(b => b.Branch)
                .Include(b => b.Borrower)
                .FirstOrDefaultAsync(m => m.BookID == bookId && m.BranchID == branchId && m.CardNo == cardNo);
            if (bookLoan == null)
            {
                return NotFound();
            }

            return View(bookLoan);
        }

        // helper to set borrower select list and map
        private void PopulateBorrowers(object? selected = null)
        {
            var borrowers = _context.Borrowers.AsNoTracking().ToList();
            ViewData["BorrowerList"] = new SelectList(borrowers, "CardNo", "BorrowerName", selected);
            // create map for client-side use
            ViewBag.BorrowerMap = borrowers.ToDictionary(b => b.CardNo, b => b.BorrowerName);
        }

        // GET: BookLoans/Create
        public IActionResult Create()
        {
            ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID");
            ViewData["BranchID"] = new SelectList(_context.LibraryBranches, "BranchID", "BranchID");
            PopulateBorrowers();
            return View();
        }

        // POST: BookLoans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookID,BranchID,CardNo,DateOut,DateDue")] BookLoan bookLoan)
        {
            // server-side existence validation
            if (!_context.Books.Any(b => b.BookID == bookLoan.BookID))
            {
                ModelState.AddModelError("BookID", "Selected Book does not exist.");
            }
            if (!_context.LibraryBranches.Any(b => b.BranchID == bookLoan.BranchID))
            {
                ModelState.AddModelError("BranchID", "Selected Branch does not exist.");
            }
            if (!_context.Borrowers.Any(b => b.CardNo == bookLoan.CardNo))
            {
                ModelState.AddModelError("CardNo", "Selected Borrower does not exist.");
            }

            if (ModelState.IsValid)
            {
                // Use CardNo as FK
                bookLoan.Borrower = null; // ensure navigation not inserted

                _context.Add(bookLoan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID", bookLoan.BookID);
            ViewData["BranchID"] = new SelectList(_context.LibraryBranches, "BranchID", "BranchID", bookLoan.BranchID);
            PopulateBorrowers(bookLoan.CardNo);
            return View(bookLoan);
        }

        // GET: BookLoans/Edit?bookId=1&branchId=2&cardNo=3
        public async Task<IActionResult> Edit(int? bookId, int? branchId, int? cardNo, bool modal = false)
        {
            if (bookId == null || branchId == null || cardNo == null)
            {
                return NotFound();
            }

            var bookLoan = await _context.BookLoans.FindAsync(bookId, branchId, cardNo);
            if (bookLoan == null)
            {
                return NotFound();
            }
            ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID", bookLoan.BookID);
            ViewData["BranchID"] = new SelectList(_context.LibraryBranches, "BranchID", "BranchID", bookLoan.BranchID);
            PopulateBorrowers(bookLoan.CardNo);

            if (modal)
            {
                return PartialView("_EditModal", bookLoan);
            }

            return View(bookLoan);
        }

        // POST: BookLoans/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int bookId, int branchId, int cardNo, [Bind("BookID,BranchID,CardNo,DateOut,DateDue")] BookLoan bookLoan)
        {
            if (bookId != bookLoan.BookID || branchId != bookLoan.BranchID || cardNo != bookLoan.CardNo)
            {
                return NotFound();
            }

            // server-side existence validation
            if (!_context.Books.Any(b => b.BookID == bookLoan.BookID))
            {
                ModelState.AddModelError("BookID", "Selected Book does not exist.");
            }
            if (!_context.LibraryBranches.Any(b => b.BranchID == bookLoan.BranchID))
            {
                ModelState.AddModelError("BranchID", "Selected Branch does not exist.");
            }
            if (!_context.Borrowers.Any(b => b.CardNo == bookLoan.CardNo))
            {
                ModelState.AddModelError("CardNo", "Selected Borrower does not exist.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    bookLoan.Borrower = null; // avoid accidental navigation insert
                    _context.Update(bookLoan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookLoanExists(bookLoan.BookID, bookLoan.BranchID, bookLoan.CardNo))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                // If ajax/modal submit, return JSON so client can handle closure
                var xrw = Request?.Headers["X-Requested-With"].ToString();
                if (string.Equals(xrw, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
                {
                    var borrowerName = _context.Borrowers.Find(bookLoan.CardNo)?.BorrowerName ?? string.Empty;
                    return Json(new {
                        success = true,
                        dateOut = bookLoan.DateOut.ToString("g"),
                        dateDue = bookLoan.DateDue.ToString("g"),
                        borrowerName = borrowerName
                    });
                }

                return RedirectToAction(nameof(Index));
            }
            ViewData["BookID"] = new SelectList(_context.Books, "BookID", "BookID", bookLoan.BookID);
            ViewData["BranchID"] = new SelectList(_context.LibraryBranches, "BranchID", "BranchID", bookLoan.BranchID);
            PopulateBorrowers(bookLoan.CardNo);

            var xr = Request?.Headers["X-Requested-With"].ToString();
            if (string.Equals(xr, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
            {
                // return partial with validation messages
                return PartialView("_EditModal", bookLoan);
            }

            return View(bookLoan);
        }

        // GET: BookLoans/Delete?bookId=1&branchId=2&cardNo=3
        public async Task<IActionResult> Delete(int? bookId, int? branchId, int? cardNo)
        {
            if (bookId == null || branchId == null || cardNo == null)
            {
                return NotFound();
            }

            var bookLoan = await _context.BookLoans
                .Include(b => b.Book)
                .Include(b => b.Branch)
                .Include(b => b.Borrower)
                .FirstOrDefaultAsync(m => m.BookID == bookId && m.BranchID == branchId && m.CardNo == cardNo);
            if (bookLoan == null)
            {
                return NotFound();
            }

            return View(bookLoan);
        }

        // POST: BookLoans/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int bookId, int branchId, int cardNo)
        {
            var bookLoan = await _context.BookLoans.FindAsync(bookId, branchId, cardNo);
            if (bookLoan != null)
            {
                _context.BookLoans.Remove(bookLoan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookLoanExists(int bookId, int branchId, int cardNo)
        {
            return _context.BookLoans.Any(e => e.BookID == bookId && e.BranchID == branchId && e.CardNo == cardNo);
        }
    }
}

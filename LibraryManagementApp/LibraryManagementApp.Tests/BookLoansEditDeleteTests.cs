// Tests: BookLoansEditDeleteTests
// Purpose: Unit tests for BookLoans Edit/Delete behaviors using in-memory EF Core context

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using LibraryManagementApp.Data;
using LibraryManagementApp.Models;
using LibraryManagementApp.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApp.Tests
{
    public class BookLoansEditDeleteTests
    {
        private LibraryContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new LibraryContext(options);
        }

        [Fact]
        public async Task Edit_ReturnsView_WhenReferencedEntitiesMissing()
        {
            using var context = CreateInMemoryContext();
            var controller = new BookLoansController(context);

            // seed one loan with invalid refs (no Book/Branch/Borrower present)
            var loan = new BookLoan { BookID = 1, BranchID = 1, CardNo = 1, DateOut = DateTime.Now, DateDue = DateTime.Now.AddDays(1) };
            context.BookLoans.Add(loan);
            await context.SaveChangesAsync();

            // attempt to edit but keep composite key same so controller will validate referenced entities
            var edited = new BookLoan { BookID = 1, BranchID = 1, CardNo = 1, DateOut = DateTime.Now, DateDue = DateTime.Now.AddDays(2) };
            var result = await controller.Edit(1,1,1, edited);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
        }

        [Fact]
        public async Task Delete_Removes_Record()
        {
            using var context = CreateInMemoryContext();
            var book = new Book { Title = "T", PublisherName = "P" };
            var branch = new LibraryBranch { BranchName = "B", BranchAddress = "A" };
            var borrower = new Borrower { BorrowerName = "Bob", BorrowerAddress = "Addr", Phone = "123" };
            context.Books.Add(book);
            context.LibraryBranches.Add(branch);
            context.Borrowers.Add(borrower);
            await context.SaveChangesAsync();

            var loan = new BookLoan { BookID = book.BookID, BranchID = branch.BranchID, CardNo = borrower.CardNo, DateOut = DateTime.Now, DateDue = DateTime.Now.AddDays(1) };
            context.BookLoans.Add(loan);
            await context.SaveChangesAsync();

            var controller = new BookLoansController(context);
            var result = await controller.DeleteConfirmed(loan.BookID, loan.BranchID, loan.CardNo);
            Assert.IsType<RedirectToActionResult>(result);
            Assert.False(await context.BookLoans.AnyAsync(b => b.BookID == loan.BookID && b.BranchID == loan.BranchID && b.CardNo == loan.CardNo));
        }
    }
}

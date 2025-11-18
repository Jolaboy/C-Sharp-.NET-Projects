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
    public class BookLoansControllerTests
    {
        private LibraryContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new LibraryContext(options);
        }

        [Fact]
        public async Task Create_ReturnsView_WhenReferencedEntitiesMissing()
        {
            using var context = CreateInMemoryContext();
            var controller = new BookLoansController(context);

            var loan = new BookLoan
            {
                BookID = 999, // not present
                BranchID = 999,
                CardNo = 999,
                DateOut = DateTime.Now,
                DateDue = DateTime.Now.AddDays(14)
            };

            var result = await controller.Create(loan);

            // Should return a ViewResult because ModelState is invalid
            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.Contains(controller.ModelState, kvp => kvp.Key == "BookID" || kvp.Key == "BranchID" || kvp.Key == "CardNo");
        }

        [Fact]
        public async Task Create_Succeeds_WhenReferencedEntitiesExist()
        {
            using var context = CreateInMemoryContext();
            // seed required entities
            var book = new Book { Title = "T", PublisherName = "P" };
            context.Books.Add(book);
            var branch = new LibraryBranch { BranchName = "B", BranchAddress = "A" };
            context.LibraryBranches.Add(branch);
            var borrower = new Borrower { BorrowerName = "Bob", BorrowerAddress = "Addr", Phone = "123" };
            context.Borrowers.Add(borrower);
            await context.SaveChangesAsync();

            var controller = new BookLoansController(context);

            var loan = new BookLoan
            {
                BookID = book.BookID,
                BranchID = branch.BranchID,
                CardNo = borrower.CardNo,
                DateOut = DateTime.Now,
                DateDue = DateTime.Now.AddDays(14)
            };

            var result = await controller.Create(loan);
            Assert.IsType<RedirectToActionResult>(result);
        }
    }
}

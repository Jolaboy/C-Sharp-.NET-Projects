using LibraryManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApp.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Borrower> Borrowers { get; set; }
        public DbSet<LibraryBranch> LibraryBranches { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<BookLoan> BookLoans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookAuthor>().HasKey(ba => new { ba.BookID, ba.AuthorName });
            modelBuilder.Entity<BookCopy>().HasKey(bc => new { bc.BookID, bc.BranchID });
            modelBuilder.Entity<BookLoan>().HasKey(bl => new { bl.BookID, bl.BranchID, bl.CardNo });

            // Explicit Book -> Publisher FK (use string PublisherName)
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Publisher)
                .WithMany(p => p.Books)
                .HasForeignKey(b => b.PublisherName)
                .IsRequired();
        }
    }
}

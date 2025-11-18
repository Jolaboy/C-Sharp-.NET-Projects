// Model: Book
// Purpose: Represents a library book with metadata such as title, publisher, and relationships to authors and copies.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace LibraryManagementApp.Models
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        // explicit FK property
        [Required]
        public string PublisherName { get; set; } = string.Empty;

        // tell EF that PublisherName is the FK for this navigation
        [ForeignKey(nameof(PublisherName))]
        public Publisher? Publisher { get; set; }

        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
        public ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();
    }
}

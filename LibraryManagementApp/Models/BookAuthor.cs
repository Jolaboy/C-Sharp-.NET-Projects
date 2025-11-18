// Model: BookAuthor
// Purpose: Represents the many-to-many relationship between Books and Authors.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementApp.Models
{
    public class BookAuthor
    {
        public int BookID { get; set; }

        [Required]
        public string AuthorName { get; set; } = string.Empty;

        [ForeignKey(nameof(BookID))]
        public Book? Book { get; set; }
    }
}

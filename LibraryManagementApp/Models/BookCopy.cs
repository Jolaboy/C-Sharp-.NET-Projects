// Model: BookCopy
// Purpose: Represents the number of copies of a Book at a LibraryBranch.

using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementApp.Models
{
    public class BookCopy
    {
        public int BookID { get; set; }
        public int BranchID { get; set; }

        public int Number_of_Copies { get; set; }

        [ForeignKey(nameof(BookID))]
        public Book? Book { get; set; }

        [ForeignKey(nameof(BranchID))]
        public LibraryBranch? Branch { get; set; }
    }
}

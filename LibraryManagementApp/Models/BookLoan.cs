// Model: BookLoan
// Purpose: Represents a loaned book record linking Book, LibraryBranch and Borrower.
// Notes: Composite key (BookID, BranchID, CardNo). DateOut/DateDue track loan period.

using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementApp.Models
{
    public class BookLoan
    {
        public int BookID { get; set; }
        public int BranchID { get; set; }
        public int CardNo { get; set; }

        public DateTime DateOut { get; set; }
        public DateTime DateDue { get; set; }

        [ForeignKey(nameof(BookID))]
        public Book? Book { get; set; }
            
        [ForeignKey(nameof(BranchID))]
        public LibraryBranch? Branch { get; set; }

        // Use CardNo as FK to Borrower
        [ForeignKey(nameof(CardNo))]
        public Borrower? Borrower { get; set; }
    }
}

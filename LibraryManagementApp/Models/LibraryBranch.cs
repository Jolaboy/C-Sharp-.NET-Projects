using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace LibraryManagementApp.Models
{
    // Model: LibraryBranch
    // Purpose: Represents a branch/location of the library with address and identifier.
    public class LibraryBranch
    {
        [Key]
        public int BranchID { get; set; }

        [Required]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        public string BranchAddress { get; set; } = string.Empty;

        public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
        public ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();
    }
}

// Model: Borrower
// Purpose: Represents a library patron (borrower) with contact information and CardNo primary key.

using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace LibraryManagementApp.Models
{
    public class Borrower
    {
        [Key]
        public int CardNo { get; set; }

        [Required]
        public string BorrowerName { get; set; } = string.Empty;

        [Required]
        public string BorrowerAddress { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        public ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();
    }
}

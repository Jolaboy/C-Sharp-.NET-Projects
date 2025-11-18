// Model: Publisher
// Purpose: Represents a book publisher with contact details used by Book entities.

using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace LibraryManagementApp.Models
{
    public class Publisher
    {
        [Key]
        [Required]
        public string PublisherName { get; set; } = string.Empty;

        [Required]
        public string PublisherAddress { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

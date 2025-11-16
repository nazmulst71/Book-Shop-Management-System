using System.ComponentModel.DataAnnotations;

namespace OnlineBookStore.Models
{
    public class BookDto
    { 
        [Required ,MaxLength(100)]
        public string Title { get; set; }
        [Required]
        public string AuthorName { get; set; }
        [Required]
        [MaxLength(100)]
        public string Description { get; set; }
        [Required]

        public int Price { get; set; }
        [Required]
        [MaxLength(100)]
        public string Category { get; set; }
        [Required]

        public IFormFile ImageFile { get; set; }

        [Required]
        public int Quantity { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Description { get; set; }

        [ForeignKey("Author")]
        public int? AuthorId { get; set; }

        public Author? Author { get; set; }

        [ForeignKey("Publisher")]
        public int? PublisherId { get; set; }

        public Publisher? Publisher { get; set; }
    }
}

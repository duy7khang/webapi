using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class Image
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        public string? Url { get; set; }
    }
}

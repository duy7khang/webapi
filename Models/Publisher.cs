using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class Publisher
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}

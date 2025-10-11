using System.ComponentModel.DataAnnotations;

namespace MVC_1.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(30)]
        public string Name { get; set; }

        [Required]
        [MinLength(10)]
        [MaxLength(60)]
        public string Description { get; set; }
    }
}

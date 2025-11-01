using System.ComponentModel.DataAnnotations;

namespace ShShope.Models
{
    public class Category
    {
        public int Id { get; set; }
        [MinLength(3)]
        [Required]
        [MaxLength(10)]
        public string Name { get; set; }
        List<Product> Products { get; set; }
    }
}

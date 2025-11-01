using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ShShope.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Product Name is required")]
        [MinLength(3, ErrorMessage = "Product Name must be at least 3 characters long")]
        [MaxLength(100, ErrorMessage = "Product Name cannot exceed 100 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [MinLength(10, ErrorMessage = "Description must be at least 10 characters long")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Quantity is required")]
        [Range(0,int.MaxValue, ErrorMessage = "Quantity must be a non-negative number")]
        public int Quantity { get; set; }
        [Required(ErrorMessage = "Rate is required")]
        [Range(0.01, 100000, ErrorMessage = "Rate must be between 1 and 5")]
        public int Price { get; set; }
        [Required(ErrorMessage = "Rate is required")]
        [Range(1, 5, ErrorMessage = "Rate must be between 1 and 5")]
        public int Rate { get; set; }
        [ValidateNever]
        public string Image { get; set; }

        public int CategoryId { get; set; }
        [ValidateNever]
        public Category Category { get; set; }
    }
}

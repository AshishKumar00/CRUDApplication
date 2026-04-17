using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace CRUDWithAjaxApplication.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Price  is required")]
        [Range(1, 10000)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        public int CategoryId { get; set; }

        public Category Category { get; set; }
    }
}

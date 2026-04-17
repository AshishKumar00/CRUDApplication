using System.ComponentModel.DataAnnotations;

namespace CRUDWithAjaxApplication.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name can't be blank")]
        public string Name { get; set; }

        [Required(ErrorMessage = "City can't be blank")]
        public string City { get; set; }

        [Required(ErrorMessage = "State can't be blank")]
        public string State { get; set; }

        [Required]
        public decimal? Salary { get; set; }
    }
}

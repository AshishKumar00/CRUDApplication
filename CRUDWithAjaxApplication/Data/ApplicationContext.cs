using CRUDWithAjaxApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUDWithAjaxApplication.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }
       
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Category> Categoryies{ get; set; }
        public DbSet<Product> Products { get; set; }


    }
}

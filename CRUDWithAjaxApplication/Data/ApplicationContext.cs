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
    }
}

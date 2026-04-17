using CRUDWithAjaxApplication.Data;
using CRUDWithAjaxApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUDWithAjaxApplication.Controllers.Ajax
{
    public class AjaxController : Controller
    {
        private readonly ApplicationContext context;
        public AjaxController(ApplicationContext _context)
        {
            context = _context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult EmployeeList()
        {
            var data = context.Employees.ToList(); 
            return new JsonResult(data);  
        }

        [HttpPost]
        public JsonResult AddEmployee(Employee employee)
        {
            var emp = new Employee()
            {
                Name = employee.Name,
                State = employee.State,
                City = employee.City,
                Salary = employee.Salary
            };

            context.Employees.Add(emp);
            context.SaveChanges();

            return new JsonResult("Data is Saved");
        }

        public JsonResult Delete(int id)
        {
            var data = context.Employees.Where(e => e.Id == id).SingleOrDefault();
            context.Employees.Remove(data);
            context.SaveChanges();
            return new JsonResult("Data Deleted");
        }


        public JsonResult Edit(int id)
        {
            var data = context.Employees.Where(e => e.Id == id).SingleOrDefault();
            return new JsonResult(data);
        }

        [HttpPost]
        public JsonResult Update(Employee employee)
        {
            context.Employees.Update(employee); 
            context.SaveChanges();  
            return new JsonResult("Record Updated!");  
        }

        [HttpGet]
        public JsonResult SearchEmployee(string name)
        {
            var data = context.Employees
                .Where(x => x.Name.Contains(name))
                .ToList();

            return Json(data);
        }

        [HttpGet]
        public JsonResult GetEmployees(string search, int page = 1, int pageSize = 5)
        {
            var query = context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Name.Contains(search));
            }

            int totalRecords = query.Count();

            var data = query
                .OrderBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            return Json(new { data = data, totalPages = totalPages });
        }

    }
}
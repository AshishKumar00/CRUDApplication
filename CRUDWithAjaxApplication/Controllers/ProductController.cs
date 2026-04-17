using CRUDWithAjaxApplication.Data;
using CRUDWithAjaxApplication.Models;
using CRUDWithAjaxApplication.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CRUDWithAjaxApplication.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationContext _context;
        public ProductController(ApplicationContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            //var products = await _context.Products.ToListAsync();
            //return View(products);

            var data = (from p in _context.Products
                        join c in _context.Categoryies
                        on p.CategoryId equals c.Id
                        select new ProductViewModel
                        {
                            Id = p.Id,
                            ProductName = p.ProductName,
                            Price = p.Price,
                            CategoryName = c.CategoryName
                        }).ToList();

            return View(data);
        }

        public IActionResult Create()
        {
            ViewBag.CategoryList = new SelectList(
                _context.Categoryies,
                "Id",              // Value (saved in DB)
                "CategoryName"    // Text (shown in UI)
            );

            return View();
        }

        [HttpPost]
        public IActionResult Create(Product model)
        {

            if (!ModelState.IsValid)
            {
                _context.Products.Add(model);
                _context.SaveChanges();

                TempData["msg"] = "Product created successfully";
            }

            return RedirectToAction("Index");

        }


        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            ViewBag.CategoryList = new SelectList(
                _context.Categoryies,
                "Id",
                "CategoryName",
                product.CategoryId   // pre-select value
            );

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product model)
        {
            try
            {
        
                if (!ModelState.IsValid)
                {
                    _context.Products.Update(model);
                    _context.SaveChanges();

                    TempData["msg"] = "Product updated successfully";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return RedirectToAction("Index");
        }


        //[HttpPost]
        //public IActionResult Delete(int id)
        //{
        //    try
        //    {
        //        var product = _context.Products.Find(id);

        //        if (product != null)
        //        {
        //            _context.Products.Remove(product);
        //            _context.SaveChanges();
        //        }

        //        TempData["msg"] = "Product deleted successfully";
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["msg"] = ex.Message;
        //    }

        //    return RedirectToAction("Index");
        //}


        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var product = _context.Products.Find(id);

                if (product != null)
                {
                    _context.Products.Remove(product);
                    _context.SaveChanges();

                    return Json(new { success = true });
                }

                return Json(new { success = false });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public JsonResult CheckDuplicate(string productName)
        {
            var exists = _context.Products
                         .Any(x => x.ProductName == productName);
            return Json(exists);
        }

    }
}

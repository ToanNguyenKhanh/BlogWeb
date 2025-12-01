
using BlogWeb.DI.Interfaces;
using BlogWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogWeb.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _repo;

        public ProductsController(IProductRepository repo)
        {
            _repo = repo;
        }
        [Route("")]          
        [Route("index")]
        public IActionResult Index()
        {
            return View(); 
        }

        //[HttpGet]
        //public IActionResult GetAll()
        //{
        //    var products = _repo.GetAll();
        //    return Json(new { success = true, data = products });
        //}
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _repo.GetAll().Select(p => new
            {
                productId = p.ProductId,
                productName = p.ProductName,
                productWeight = p.ProductWeight,
                productLength = p.ProductLength,
                productWidth = p.ProductWidth
            });

            return Json(new { success = true, data = products });
        }


        [HttpGet]
        public IActionResult GetById(int id)
        {
            var product = _repo.GetById(id);
            if (product == null)
                return Json(new { success = false, message = "Product not found" });

            return Json(new { success = true, data = product });
        }
        
        [HttpPost]
        public IActionResult Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            _repo.Add(product);
            return Json(new { success = true, message = "Product created" });
        }

        
        [HttpPost]
        public IActionResult Edit([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            _repo.Update(product);
            return Json(new { success = true, message = "Product updated" });
        }

        
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
                return Json(new { success = false, message = "Invalid ID" });

            try
            {
                _repo.Delete(id);
                return Json(new { success = true, message = "Product deleted" });
            }
            catch
            {
                return Json(new { success = false, message = "Delete failed" });
            }
        }
    }
}

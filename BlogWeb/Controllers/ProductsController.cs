using BlogWeb.DI.Interfaces;
using BlogWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;

namespace BlogWeb.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _repo;

        public ProductsController(IProductRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _repo.GetAllAsync();
            return Json(new { success = true, data = products });
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
                return Json(new { success = false, message = "Product not found" });

            return Json(new { success = true, data = product });
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            await _repo.AddAsync(product);
            return Json(new { success = true, message = "Product created" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product); // TRẢ VỀ TRANG HTML RIÊNG + DỮ LIỆU SẴN
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] Product product)
        {
            if (!ModelState.IsValid) return Json(new { success = false, message = "Dữ liệu lỗi!" });
            await _repo.UpdateAsync(product);
            return Json(new { success = true, message = "Cập nhật thành công!" });
        }   

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return Json(new { success = false, message = "Invalid ID" });

            int deletedRows = await _repo.DeleteAsync(id);

            if (deletedRows > 0)
                return Json(new { success = true, message = "Deleted successfully" });

            return Json(new { success = false, message = "Product not found" });
        }
    }
}

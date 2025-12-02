using BlogWeb.DI.Interfaces;
using BlogWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogWeb.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerRepository _repo;

        public CustomersController(ICustomerRepository repo)
        {   
            _repo = repo;
        }
        //[HttpGet]
        //public IActionResult GetAllCustomers()
        //{
        //    var customers = _repo.GetAll();
        //    return Json(new { success = true, data = customers });
        //}
    }
}
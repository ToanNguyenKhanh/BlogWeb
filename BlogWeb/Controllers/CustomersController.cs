using BlogWeb.Data;
using Microsoft.AspNetCore.Mvc;

namespace BlogWeb.Controllers
{
    public class CustomersController : Controller
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }
    }
}

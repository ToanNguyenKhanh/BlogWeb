using BlogWeb.Data;
using BlogWeb.DI.Interfaces;
using BlogWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogWeb.DI.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;
        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Customer> GetAll()
        {
            var customer = _context.Customers.ToList();
            return customer;
        }
        public Customer GetById(int id)
        {
            var customer = _context.Customers.Find(id);
            return customer;
        }
        public void Add (Customer customer)
        {
            _context.Customers.Add(customer);
        }
        public void Update (Customer customer)
        {
            _context.Customers.Update(customer);
        }
        public void Delete (int id)
        {
            _context.Customers.ExecuteDelete();
            _context.SaveChanges();
        }
    }
}

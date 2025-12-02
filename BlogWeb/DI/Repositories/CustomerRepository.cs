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

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            var customers = await _context.Customers.ToListAsync();
            return customers;
        }
        public async Task<Customer> GetByIdAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            return customer;
        }
        public async Task<Customer> AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);   
            await _context.SaveChangesAsync();           
            return customer;                               
        }

        public async Task<Customer> UpdateAsync (Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
            return customer;
        }
        public async Task<int> DeleteAsync(int id)
        {
            var customer = await _context.Products.FindAsync(id);
            if (customer != null)
            {
                _context.Products.Remove(customer);
                await _context.SaveChangesAsync();
            }
            return 0;
        }

    }
}

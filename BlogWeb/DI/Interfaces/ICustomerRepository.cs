using BlogWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogWeb.DI.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();    
        Task<Customer> GetByIdAsync(int id);
        Task<Customer> AddAsync(Customer customer);
        Task<Customer> UpdateAsync(Customer customer);
        Task<int> DeleteAsync(int id);
    }
}

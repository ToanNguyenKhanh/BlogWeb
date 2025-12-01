using BlogWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogWeb.DI.Interfaces
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetAll();
        Customer GetById(int id);
        void Add (Customer customer);
        void Update (Customer customer);
        void Delete (int id);
    }
}

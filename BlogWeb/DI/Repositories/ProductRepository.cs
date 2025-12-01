using BlogWeb.Data;
using BlogWeb.DI.Interfaces;
using BlogWeb.Models;
using System;

namespace BlogWeb.DI.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context; 
        public ProductRepository (AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAll()
        {
            var products = _context.Products.ToList();
            return products;
        }

        public Product? GetById(int id)
        {
            var product = _context.Products.Find(id);
            return product;
        }
        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }
        public void Update(Product product) 
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null) 
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }       
    }
}

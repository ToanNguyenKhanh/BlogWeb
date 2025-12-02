using BlogWeb.Data;
using BlogWeb.DI.Interfaces;
using BlogWeb.Models;
using Microsoft.EntityFrameworkCore;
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

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            var products = await _context.Products.ToListAsync();
            return products;            
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            return product;
        }
        public async Task<Product> AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);   
            await _context.SaveChangesAsync();          
            return product;                               
        }

        public async Task<Product> UpdateAsync(Product product) 
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<int> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {   
                _context.Products.Remove(product);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }       
    }
}

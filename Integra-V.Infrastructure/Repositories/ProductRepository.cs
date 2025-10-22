using Integra_V.Application.IRepositories;
using Integra_V.Domain.Models;
using Integra_V.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId) =>
         await _dbSet
           .Where(p => p.CategoryId == categoryId)
           .Include(p => p.Category)
           .Include(p => p.SubCategory)
           .ToListAsync();
        public async Task<IEnumerable<Product>> GetBySubCategoryAsync(int subcategoryId) =>
         await _dbSet
           .Where(p => p.SubCategoryId == subcategoryId)
           .Include(p => p.Category)
           .Include(p => p.SubCategory)
           .ToListAsync();

        public async Task<List<Product>> SearchByNameAsync(string name)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Where(p => p.Name.ToLower().Contains(name.ToLower()))
                .ToListAsync();
        }
        public override async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .ToListAsync();
        }


    }
}

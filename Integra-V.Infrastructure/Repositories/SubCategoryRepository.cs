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
    public class SubCategoryRepository : GenericRepository<SubCategory>, ISubCategoryRepository
    {
        public SubCategoryRepository(AppDbContext context) : base(context)
        {
        }
        public override async Task<SubCategory?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(sc => sc.Category)
                .Include(sc => sc.Products)
                .FirstOrDefaultAsync(sc => sc.Id == id);
        }
        public override async Task<IEnumerable<SubCategory>> GetAllAsync()
        {
            return await _dbSet
                .Include(sc => sc.Category)
                .Include(sc => sc.Products)
                .ToListAsync();
        }
        public async Task<IEnumerable<SubCategory>> GetByCategoryIdAsync(int categoryId)
        {
            return await _dbSet
                .Include(sc => sc.Products)
                .Where(sc => sc.CategoryId == categoryId)
                .ToListAsync();
        }
    }
}

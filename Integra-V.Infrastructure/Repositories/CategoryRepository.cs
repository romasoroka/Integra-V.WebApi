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
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<Category?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Products)
                .Include(c => c.SubCategories)
                    .ThenInclude(sc => sc.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public override async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _dbSet
                .Include(c => c.Products)
                .Include(c => c.SubCategories)
                    .ThenInclude(sc => sc.Products)
                .ToListAsync();
        }
    }
}

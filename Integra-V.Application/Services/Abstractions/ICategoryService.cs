using Integra_V.Application.Categories.Commands;
using Integra_V.Application.Categories.Dtos;
using Integra_V.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services.Abstractions
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<CategoryDto> CreateAsync(CreateCategoryCommand category);
        Task<bool> UpdateAsync(UpdateCategoryCommand category);  
        Task<bool> DeleteAsync(int id);
    }
}

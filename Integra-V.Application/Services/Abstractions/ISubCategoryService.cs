using Integra_V.Application.SubCategories.Commands;
using Integra_V.Application.SubCategories.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services.Abstractions
{
    public interface ISubCategoryService
    {
        Task<IEnumerable<SubCategoryDto>> GetAllAsync();
        Task<SubCategoryDto?> GetByIdAsync(int id);
        Task<IEnumerable<SubCategoryDto>> GetByCategoryIdAsync(int categoryId);
        Task<SubCategoryDto> CreateAsync(CreateSubCategoryCommand command);
        Task<bool> UpdateAsync(UpdateSubCategoryCommand command);
        Task<bool> DeleteAsync(int id);
    }
}

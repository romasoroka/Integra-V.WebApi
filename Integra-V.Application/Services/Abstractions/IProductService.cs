using Integra_V.Application.Products.Commands;
using Integra_V.Application.Products.Dtos;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services.Abstractions
{
    public interface IProductService
    {
        Task<IEnumerable<ProductShortDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<ProductDto>> GetBySubCategoryAsync(int subcategoryId);
        Task<IEnumerable<ProductDto>> SearchByNameAsync(string name);
        Task<ProductDto> CreateAsync(CreateProductCommand command);
        Task<bool> AddImagesAsync(int productId, List<IFormFile> images);
        Task<bool> DeleteImageAsync(int productId, string imageUrl);
        Task<bool> UpdateAsync(UpdateProductCommand command);
        Task<bool> DeleteAsync(int id);
    }
}

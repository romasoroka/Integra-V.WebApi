using AutoMapper;
using Integra_V.Application.Categories.Commands;
using Integra_V.Application.Categories.Dtos;
using Integra_V.Application.IRepositories;
using Integra_V.Application.Services.Abstractions;
using Integra_V.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;
        public CategoryService(ICategoryRepository categoryRepo, IMapper mapper, IProductRepository productRepo)
        {
            _categoryRepo = categoryRepo;
            _mapper = mapper;
            _productRepo = productRepo;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepo.GetAllAsync();  
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);  
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id); 
            return category == null ? null : _mapper.Map<CategoryDto>(category);  
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryCommand command)  
        {
            var category = _mapper.Map<Category>(command); 
            await _categoryRepo.AddAsync(category);        
            return _mapper.Map<CategoryDto>(category);      
        }

        public async Task<bool> UpdateAsync(UpdateCategoryCommand command) 
        {
            var existingCategory = await _categoryRepo.GetByIdAsync(command.Id);  
            if (existingCategory == null)
                return false;

            _mapper.Map(command, existingCategory);  
            return await _categoryRepo.UpdateAsync(existingCategory);  
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);  
            if (category == null)
                return false;

            return await _categoryRepo.RemoveAsync(category);
        }
    }
}

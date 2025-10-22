using AutoMapper;
using Integra_V.Application.IRepositories;
using Integra_V.Application.Services.Abstractions;
using Integra_V.Application.SubCategories.Commands;
using Integra_V.Application.SubCategories.Dtos;
using Integra_V.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly IProductRepository _productRepo;
        private readonly ISubCategoryRepository _subCategoryRepo;
        private readonly IMapper _mapper;

        public SubCategoryService(ISubCategoryRepository subCategoryRepo, IMapper mapper, IProductRepository productRepo)
        {
            _subCategoryRepo = subCategoryRepo;
            _mapper = mapper;
            _productRepo = productRepo;
        }

        public async Task<IEnumerable<SubCategoryDto>> GetAllAsync()
        {
            var subCategories = await _subCategoryRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<SubCategoryDto>>(subCategories);
        }

        public async Task<SubCategoryDto?> GetByIdAsync(int id)
        {
            var subCategory = await _subCategoryRepo.GetByIdAsync(id);
            return subCategory == null ? null : _mapper.Map<SubCategoryDto>(subCategory);
        }

        public async Task<IEnumerable<SubCategoryDto>> GetByCategoryIdAsync(int categoryId)
        {
            var subCategories = await _subCategoryRepo.GetByCategoryIdAsync(categoryId);
            return _mapper.Map<IEnumerable<SubCategoryDto>>(subCategories);
        }

        public async Task<SubCategoryDto> CreateAsync(CreateSubCategoryCommand command)
        {
            var subCategory = _mapper.Map<SubCategory>(command);
            await _subCategoryRepo.AddAsync(subCategory);
            return _mapper.Map<SubCategoryDto>(subCategory);
        }

        public async Task<bool> UpdateAsync(UpdateSubCategoryCommand command)
        {
            var existing = await _subCategoryRepo.GetByIdAsync(command.Id);
            if (existing == null)
                return false;

            _mapper.Map(command, existing);
            return await _subCategoryRepo.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subCategory = await _subCategoryRepo.GetByIdAsync(id);
            if (subCategory == null)
                return false;

            //var products = await _productRepo.GetBySubCategoryAsync(id);

            //if (products.Any()) 
            //{
            //    return false; 
            //}

            return await _subCategoryRepo.RemoveAsync(subCategory);
        }
    }
}

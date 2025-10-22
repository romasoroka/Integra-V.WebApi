using AutoMapper;
using Integra_V.Application.IRepositories;
using Integra_V.Application.Products.Commands;
using Integra_V.Application.Products.Dtos;
using Integra_V.Application.Services.Abstractions;
using Integra_V.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private const string ImagesFolder = "uploads/products";

        public ProductService(IProductRepository productRepo, IMapper mapper, IWebHostEnvironment env)
        {
            _productRepo = productRepo;
            _mapper = mapper;
            _env = env;
        }

        public async Task<IEnumerable<ProductShortDto>> GetAllAsync()
        {
            var products = await _productRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductShortDto>>(products);
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            return product == null ? null : _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId)
        {
            var products = await _productRepo.GetByCategoryAsync(categoryId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
        public async Task<IEnumerable<ProductDto>> GetBySubCategoryAsync(int subcategoryId)
        {
            var products = await _productRepo.GetBySubCategoryAsync(subcategoryId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }


        public async Task<IEnumerable<ProductDto>> SearchByNameAsync(string name)
        {
            var products = await _productRepo.SearchByNameAsync(name);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> CreateAsync(CreateProductCommand command)
        {
            var product = _mapper.Map<Product>(command);

            await _productRepo.AddAsync(product);
            return _mapper.Map<ProductDto>(product);
        }
        public async Task<bool> AddImagesAsync(int productId, List<IFormFile> images)
        {
            if (images == null || images.Count == 0)
                return false;

            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                return false;

            var savedImages = await SaveImagesAsync(images);
            if (savedImages == null || savedImages.Count == 0)
                return false;

            var currentImages = product.ProductImages ?? new List<string>();
            currentImages.AddRange(savedImages.Distinct()); 

            product.ProductImages = currentImages;

            await _productRepo.UpdateAsync(product);

            return true;
        }

        public async Task<bool> UpdateAsync(UpdateProductCommand command)
        {
            var existing = await _productRepo.GetByIdAsync(command.Id);
            if (existing == null) return false;

            _mapper.Map(command, existing);

            return await _productRepo.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return false;

            if (product.ProductImages != null && product.ProductImages.Any())
            {
                await DeleteImagesAsync(product.ProductImages);
            }

            return await _productRepo.RemoveAsync(product);
        }
        public async Task<bool> DeleteImageAsync(int productId, string imageUrl)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                return false;

            var images = product.ProductImages?.ToList() ?? new List<string>();
            if (!images.Any())
                return false;

            imageUrl = imageUrl.TrimStart('/', '\\').Replace("\\", "/");

            var imageToRemove = images.FirstOrDefault(img =>
                string.Equals(img.TrimStart('/', '\\').Replace("\\", "/"),
                              imageUrl,
                              StringComparison.OrdinalIgnoreCase));

            if (imageToRemove == null)
                return false;

            await DeleteImagesAsync(new List<string> { imageToRemove });

            images.Remove(imageToRemove);
            product.ProductImages = images;
            await _productRepo.UpdateAsync(product);

            return true;
        }



        private async Task<List<string>> SaveImagesAsync(List<IFormFile> files)
        {
            var urls = new List<string>();
            if (files == null || !files.Any()) return urls;

            var wwwroot = _env.WebRootPath;
            if (string.IsNullOrEmpty(wwwroot))
                wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var imagesDir = Path.Combine(wwwroot, ImagesFolder);
            if (!Directory.Exists(imagesDir))
                Directory.CreateDirectory(imagesDir);

            foreach (var file in files)
            {
                if (file == null || file.Length == 0) continue;

                var ext = Path.GetExtension(file.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var fullPath = Path.Combine(imagesDir, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await file.CopyToAsync(stream);

                urls.Add($"{ImagesFolder}/{fileName}");
            }

            return urls;
        }

        private async Task DeleteImagesAsync(List<string>? urls)
        {
            if (urls == null || !urls.Any()) return;

            var wwwroot = _env.WebRootPath;
            if (string.IsNullOrEmpty(wwwroot))
                wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            foreach (var relativePath in urls)
            {
                if (string.IsNullOrWhiteSpace(relativePath)) continue;

                var cleaned = relativePath.TrimStart('/', '\\').Replace("/", Path.DirectorySeparatorChar.ToString());
                var fullPath = Path.Combine(wwwroot, cleaned);

                if (File.Exists(fullPath))
                {
                    try { File.Delete(fullPath); }
                    catch { Console.WriteLine($"Failed to delete file: {fullPath}"); }
                }
            }
        }

    }
}

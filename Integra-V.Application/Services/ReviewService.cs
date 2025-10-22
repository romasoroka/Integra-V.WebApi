using AutoMapper;
using Integra_V.Application.IRepositories;
using Integra_V.Application.Services.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using React.Domain.Entities;
using Integra_V.Application.Reviews.Commands;

namespace Integra_V.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepo;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        private const string ImagesFolder = "images";

        public ReviewService(IReviewRepository reviewRepo, IWebHostEnvironment env, IMapper mapper)
        {
            _reviewRepo = reviewRepo ?? throw new ArgumentNullException(nameof(reviewRepo));
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _reviewRepo.GetAllAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _reviewRepo.GetByIdAsync(id);
        }

        public async Task<Review> CreateAsync(CreateReviewCommand dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var review = _mapper.Map<Review>(dto);

            if (dto.ReviewImage != null)
            {
                review.ReviewImage = await SaveImageAsync(dto.ReviewImage);
            }

            await _reviewRepo.AddAsync(review);
            return review;
        }

        public async Task<bool> UpdateAsync(UpdateReviewCommand dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var existing = await _reviewRepo.GetByIdAsync(dto.Id);
            if (existing == null) return false;

            existing.Description = dto.Description;

            if (dto.ReviewImage != null)
            {
                await DeleteImageAsync(existing.ReviewImage);
                existing.ReviewImage = await SaveImageAsync(dto.ReviewImage);
            }

            return await _reviewRepo.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _reviewRepo.GetByIdAsync(id);
            if (existing == null) return false;

            await DeleteImageAsync(existing.ReviewImage);

            return await _reviewRepo.RemoveAsync(existing);
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return string.Empty;

            var wwwroot = _env.WebRootPath;
            if (string.IsNullOrEmpty(wwwroot))
            {
                wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            var imagesDir = Path.Combine(wwwroot, ImagesFolder);
            if (!Directory.Exists(imagesDir))
                Directory.CreateDirectory(imagesDir);

            var fileExt = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{fileExt}";
            var fullPath = Path.Combine(imagesDir, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"{ImagesFolder}/{fileName}";
        }

        private Task DeleteImageAsync(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return Task.CompletedTask;

            var wwwroot = _env.WebRootPath;
            if (string.IsNullOrEmpty(wwwroot))
            {
                wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            var cleaned = relativePath.TrimStart('/', '\\').Replace("/", Path.DirectorySeparatorChar.ToString());
            var fullPath = Path.Combine(wwwroot, cleaned);

            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                }
                catch
                {
                    Console.WriteLine("Failed to delete file");
                }
            }

            return Task.CompletedTask;
        }
    }
}
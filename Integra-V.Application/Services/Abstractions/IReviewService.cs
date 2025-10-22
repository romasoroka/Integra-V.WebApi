using Integra_V.Application.Reviews.Commands;
using React.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services.Abstractions
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<Review?> GetByIdAsync(int id);
        Task<Review> CreateAsync(CreateReviewCommand dto);
        Task<bool> UpdateAsync(UpdateReviewCommand dto);
        Task<bool> DeleteAsync(int id);
    }
}

using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IReviewRepository
    {
        Task AddAsync(ReviewEntity entity);
        Task<ReviewEntity> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}

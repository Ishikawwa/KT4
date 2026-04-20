using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IReadingProgressRepository
    {
        Task AddAsync(ReadingProgressEntity entity);
        Task<ReadingProgressEntity> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}

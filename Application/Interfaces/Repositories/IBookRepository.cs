using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IBookRepository
    {
        Task AddAsync(BookEntity entity);
        Task<BookEntity> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}

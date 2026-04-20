using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface ICommentRepository
    {
        Task AddAsync(CommentEntity entity);
        Task<CommentEntity> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}

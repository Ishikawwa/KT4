using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class CommentRepositories(ApplicationContext context) : ICommentRepository
    {
        public async Task AddAsync(CommentEntity entity)
        {
            await context.Comments.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Comments.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Comments.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<CommentEntity> GetByIdAsync(Guid id)
        {
            return await context.Comments.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

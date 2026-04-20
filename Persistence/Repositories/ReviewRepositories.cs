using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class ReviewRepositories(ApplicationContext context) : IReviewRepository
    {
        public async Task AddAsync(ReviewEntity entity)
        {
            await context.Reviews.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Reviews.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Reviews.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<ReviewEntity> GetByIdAsync(Guid id)
        {
            return await context.Reviews.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

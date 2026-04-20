using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class ReadingProgressRepositories(ApplicationContext context) : IReadingProgressRepository
    {
        public async Task AddAsync(ReadingProgressEntity entity)
        {
            await context.ReadingProgresses.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.ReadingProgresses.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.ReadingProgresses.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<ReadingProgressEntity> GetByIdAsync(Guid id)
        {
            return await context.ReadingProgresses.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

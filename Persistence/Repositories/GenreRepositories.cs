using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class GenreRepositories(ApplicationContext context) : IGenreRepository
    {
        public async Task AddAsync(GenreEntity entity)
        {
            await context.Genres.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Genres.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Genres.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<GenreEntity> GetByIdAsync(Guid id)
        {
            return await context.Genres.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

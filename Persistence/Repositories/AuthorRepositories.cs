using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class AuthorRepositories(ApplicationContext context) : IAuthorRepository
    {
        public async Task AddAsync(AuthorEntity entity)
        {
            await context.Authors.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Authors.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Authors.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<AuthorEntity> GetByIdAsync(Guid id)
        {
            return await context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

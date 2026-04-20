using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class BookRepositories(ApplicationContext context) : IBookRepository
    {
        public async Task AddAsync(BookEntity entity)
        {
            await context.Books.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Books.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Books.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<BookEntity> GetByIdAsync(Guid id)
        {
            return await context.Books.Include(x => x.Author).Include(x => x.Genre).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

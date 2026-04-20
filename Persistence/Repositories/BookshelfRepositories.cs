using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class BookshelfRepositories(ApplicationContext context) : IBookshelfRepository
    {
        public async Task AddAsync(BookshelfEntity entity)
        {
            await context.Bookshelves.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Bookshelves.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Bookshelves.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<BookshelfEntity> GetByIdAsync(Guid id)
        {
            return await context.Bookshelves.Include(x => x.User).Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class UserRepositories(ApplicationContext context) : IUserRepository
    {
        public async Task AddAsync(UserEntity entity)
        {
            await context.Users.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Users.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<UserEntity> GetByIdAsync(Guid id)
        {
            return await context.Users.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

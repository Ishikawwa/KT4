using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class SubscriptionRepositories(ApplicationContext context) : ISubscriptionRepository
    {
        public async Task AddAsync(SubscriptionEntity entity)
        {
            await context.Subscriptions.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await context.Subscriptions.FirstOrDefaultAsync(x => x.Id == id);

            if (entity != null)
            {
                context.Subscriptions.Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        public async Task<SubscriptionEntity> GetByIdAsync(Guid id)
        {
            return await context.Subscriptions.Include(x => x.Follower).Include(x => x.Following).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}

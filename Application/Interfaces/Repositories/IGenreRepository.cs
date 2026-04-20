using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IGenreRepository
    {
        Task AddAsync(GenreEntity entity);
        Task<GenreEntity> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}

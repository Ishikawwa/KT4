using Application.Behaviour;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.Genre
{
    public class CreateGenreCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public sealed class CreateGenreCommandHandler(IGenreRepository repository) : IRequestHandler<CreateGenreCommand, Guid>
    {
        public async Task<Guid> Handle(CreateGenreCommand request, CancellationToken cancellationToken = default)
        {
            GenreEntity genreEntity = new()
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
            };
            await repository.AddAsync(genreEntity);

            return genreEntity.Id;
        }
    }
}

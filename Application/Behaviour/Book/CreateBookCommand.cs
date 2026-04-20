using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.Book
{
    public class CreateBookCommand : IRequest<Guid>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid AuthorId { get; set; }
        public Guid GenreId { get; set; }
    }

    public sealed class CreateBookCommandHandler(IBookRepository repository) : IRequestHandler<CreateBookCommand, Guid>
    {
        public async Task<Guid> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            BookEntity entity = new()
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                AuthorId = request.AuthorId,
                GenreId = request.GenreId,
                PublishedDate = DateTime.UtcNow,
                IsPublic = true
            };

            await repository.AddAsync(entity);

            return entity.Id;
        }
    }
}

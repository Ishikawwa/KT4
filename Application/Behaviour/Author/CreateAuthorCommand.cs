using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.Author
{
    public class CreateAuthorCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public int BirthdayYear { get; set; }
    }

    public sealed class CreateAuthorCommandHandler(IAuthorRepository repository) : IRequestHandler<CreateAuthorCommand, Guid>
    {
        public async Task<Guid> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            AuthorEntity entity = new()
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                BirthdayYear = request.BirthdayYear
            };

            await repository.AddAsync(entity);

            return entity.Id;
        }
    }
}

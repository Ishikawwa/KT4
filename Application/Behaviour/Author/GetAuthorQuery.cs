using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.Author
{
    public class GetAuthorQuery : IRequest<AuthorEntity>
    {
        public Guid Id { get; set; }
    }

    public sealed class GetAuthorQueryHandler(IAuthorRepository repository) : IRequestHandler<GetAuthorQuery, AuthorEntity>
    {
        public async Task<AuthorEntity> Handle(GetAuthorQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetByIdAsync(request.Id);
        }
    }
}

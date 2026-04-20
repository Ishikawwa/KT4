using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.Book
{
    public class GetBookQuery : IRequest<BookEntity>
    {
        public Guid Id { get; set; }
    }

    public sealed class GetBookQueryHandler(IBookRepository repository) : IRequestHandler<GetBookQuery, BookEntity>
    {
        public async Task<BookEntity> Handle(GetBookQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetByIdAsync(request.Id);
        }
    }
}

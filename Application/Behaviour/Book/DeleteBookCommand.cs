using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Behaviour.Book
{
    public class DeleteBookCommand : IRequest
    {
        public Guid Id { get; set; }
    }

    public sealed class DeleteBookCommandHandler(IBookRepository repository) : IRequestHandler<DeleteBookCommand>
    {
        public async Task Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            await repository.DeleteAsync(request.Id);
        }
    }
}

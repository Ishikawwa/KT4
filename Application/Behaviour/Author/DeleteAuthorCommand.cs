using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Behaviour.Author
{
    public class DeleteAuthorCommand : IRequest
    {
        public Guid Id { get; set; }
    }

    public sealed class DeleteAuthorCommandHandler(IAuthorRepository repository) : IRequestHandler<DeleteAuthorCommand>
    {
        public async Task Handle(DeleteAuthorCommand request, CancellationToken cancellationToken)
        {
            await repository.DeleteAsync(request.Id);
        }
    }
}

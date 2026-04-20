using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Behaviour.User
{
    public class DeleteUserCommand : IRequest
    {
        public Guid Id { get; set; }
    }

    public sealed class DeleteUserCommandHandler(IUserRepository repository) : IRequestHandler<DeleteUserCommand>
    {
        public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            await repository.DeleteAsync(request.Id);
        }
    }
}

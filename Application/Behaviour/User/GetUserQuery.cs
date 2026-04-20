using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.User
{
    public class GetUserQuery : IRequest<UserEntity>
    {
        public Guid Id { get; set; }
    }

    public sealed class GetUserQueryHandler(IUserRepository repository) : IRequestHandler<GetUserQuery, UserEntity>
    {
        public async Task<UserEntity> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetByIdAsync(request.Id);
        }
    }
}

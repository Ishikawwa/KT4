using Application.Behaviour;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.Genre
{
    public class DeleteGenreCommand : IRequest
    {
        public Guid Id { get; set; }

    }
    public sealed class DeleteGenreCommandHandler(IGenreRepository repository) : IRequestHandler<DeleteGenreCommand>
    {
        public async Task Handle(DeleteGenreCommand request, CancellationToken cancellationToken = default)
        {
            await repository.DeleteAsync(request.Id);
        }
    }
}

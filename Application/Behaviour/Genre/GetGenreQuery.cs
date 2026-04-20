using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Behaviour.Genre
{
    public class GetGenreQuery : IRequest<GenreEntity>
    {
        public Guid Id { get; set; }
    }

    public sealed class GetGenresQueryHandler(IGenreRepository repository) : IRequestHandler<GetGenreQuery, GenreEntity>
    {
        public async Task<GenreEntity> Handle(GetGenreQuery request, CancellationToken cancellationToken = default)
        {
            return await repository.GetByIdAsync(request.Id);
        }
    }
}

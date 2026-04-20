using Application.Behaviour.Author;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/authors")]
    public class AuthorController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(CreateAuthorCommand command)
            => Ok(await mediator.Send(command));

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
            => Ok(await mediator.Send(new GetAuthorQuery { Id = id }));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(new DeleteAuthorCommand { Id = id });
            return Ok();
        }
    }
}

using Application.Behaviour.Review;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class ReviewController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(CreateReviewCommand command)
        {
            var id = await mediator.Send(command);
            return Ok(id);
        }
    }
}

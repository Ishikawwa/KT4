using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/bookshelves")]
    public class BookshelfController : ControllerBase
    {
        [HttpPost]
        public IActionResult Create()
        {
            return Ok();
        }

        [HttpPost("{id}/add-book")]
        public IActionResult AddBook(Guid id)
        {
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            return Ok();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/reading")]
    public class ReadingProgressController : ControllerBase
    {
        [HttpPost("progress")]
        public IActionResult UpdateProgress()
        {
            return Ok();
        }

        [HttpGet("{bookId}")]
        public IActionResult GetProgress(Guid bookId)
        {
            return Ok();
        }
    }
}

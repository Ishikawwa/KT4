using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/subscriptions")]
    public class SubscriptionController : ControllerBase
    {
        [HttpPost]
        public IActionResult Subscribe()
        {
            return Ok();
        }

        [HttpDelete]
        public IActionResult Unsubscribe()
        {
            return Ok();
        }
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Behaviour;

namespace WebApi.Controllers
{
    //[ApiController]
    //[Route("api/library")]
    //public class LibraryController(IMediator mediator) : ControllerBase
    //{

    //    [HttpPost]
    //    public async Task<Guid> CreateClassroom([FromBody] LibraryDto request)
    //    {
    //        CreateLibraryCommand command = new CreateLibraryCommand()
    //        {
    //            Name = request.Name,
    //            Address = request.Address,
    //        };

    //        Guid result = await mediator.Send(command);
    //        return result;
    //    }
    //}
}
